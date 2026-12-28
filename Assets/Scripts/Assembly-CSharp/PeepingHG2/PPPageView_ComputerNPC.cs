using Common.Utilities;
using DG.Tweening;
using FMODUnity;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using PeepingHG2.View;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2
{
	public class PPPageView_ComputerNPC : PPPageViewBase
	{
		public class NpcComputerViewMapping
		{
			public DialogueActorId OwnerID;

			public GameObject ComputerPrefab;
		}

		public enum PasswordInputMode
		{
			[InspectorName("關鍵字（調查系統）")]
			Keyword = 0,
			[InspectorName("數字鍵盤")]
			NumericKeypad = 1
		}

		[Header("Settings")]
		[ParamLabel("電腦主人")]
		[SerializeField]
		private DialogueActorId _ownerID;

		[ParamLabel("密碼輸入方式")]
		[SerializeField]
		private PasswordInputMode m_PasswordMode;

		[ParamLabel("密碼正確關鍵字")]
		[SerializeField]
		private PPKeywordId _password;

		[ParamLabel("成功登入後的新增條件ID")]
		[SerializeField]
		private string _conditionID_hacked;

		[Header("Numeric Keypad Settings")]
		[Tooltip("數字密碼，任一組相符即算答對。長度可以不同。")]
		[SerializeField]
		private string[] m_NumericPasswords;

		[ParamLabel("數字鍵盤視窗")]
		[SerializeField]
		private GameObject m_NumericKeypadViewPrefab;

		[ParamLabel("只有關鍵字模式才顯示的 UI（例如登入按鈕）")]
		[SerializeField]
		private GameObject m_KeywordModeUIRoot;

		[Header("Messenger Lock Settings")]
		[SerializeField]
		private bool m_IsMessengerLocked;

		[SerializeField]
		private string[] m_MessengerPasswords;

		[Tooltip("掛 PPMessengerLockView（輸滿自動判定）或 PPNumericKeypadView（按確認鍵判定）的 prefab 都可以。")]
		[SerializeField]
		private GameObject m_MessengerLockViewPrefab;

		[ParamLabel("聊天室解鎖後的新增條件ID")]
		[Tooltip("解鎖成功時發這個條件；之後開電腦時條件已成立就不再上鎖。留空＝每次開電腦都要輸入。")]
		[SerializeField]
		private string m_ConditionId_MessengerUnlocked;

		[ParamLabel("聊天室按鈕")]
		[SerializeField]
		private LButton m_Messenger_Btn;

		[Header("頁面")]
		[ParamLabel("聊天室")]
		[SerializeField]
		private GameObject _messengerView;

		[ParamLabel("存取控制")]
		[SerializeField]
		private GameObject _accessView;

		[ParamLabel("研究日誌")]
		[SerializeField]
		private GameObject _researchLogView;

		[ParamLabel("七大怪談")]
		[SerializeField]
		private GameObject _clozeNoteView;

		[ParamLabel("子視窗生成位置")]
		[Tooltip("留空＝生在頁面 root。指定時要放在 root 最後一個子物件（子頁沒有自己的 Canvas，靠階層順序蓋過桌面）。")]
		[SerializeField]
		private RectTransform m_SubViewRoot;

		[Header("寵物攝影機")]
		[ParamLabel("寵物攝影機按鈕")]
		[SerializeField]
		private LButton m_PetMonitor_Btn;

		[ParamLabel("未觀看紅點")]
		[SerializeField]
		private GameObject m_PetMonitor_UnreadMark;

		[ParamLabel("寵物攝影機頁面")]
		[SerializeField]
		private GameObject _petCameraView;

		[ParamLabel("寵物攝影機解鎖條件ID（留空為預設顯示）")]
		[SerializeField]
		private string _conditionID_UnlockPetCamera;

		[Header("Login UIs")]
		[SerializeField]
		private CanvasGroup _loginCanvasGroup;

		[SerializeField]
		private Image _portrait;

		[SerializeField]
		private LocalizeStringEvent _displayedPW;

		[SerializeField]
		private LocalizedString _defaultPasswordHint;

		[Header("Incorrect Password Feedback")]
		[ParamLabel("密碼錯誤提示文字")]
		[SerializeField]
		private LocalizedString _incorrectPasswordHint;

		[SerializeField]
		private float shakeDuration = 0.5f;

		[SerializeField]
		private float shakeStrength = 20f;

		[SerializeField]
		private int shakeVibrato = 10;

		[SerializeField]
		private float fadeDuration = 1f;

		[Header("SFX")]
		[Tooltip("關鍵字模式登入正確的音效。數字鍵盤模式走鍵盤 prefab 自己的 sfxRef_Success，不經過這裡。")]
		[SerializeField]
		private EventReference m_SfxRef_LoginSuccess;

		[Tooltip("關鍵字模式登入錯誤的音效。數字鍵盤模式走鍵盤 prefab 自己的 sfxRef_Fail，不經過這裡。")]
		[SerializeField]
		private EventReference m_SfxRef_LoginFail;

		private PPCharacterSettingManager _characterSettingManager;

		private PPPetCameraManager m_PetCameraManager;

		private string currPassword;

		private PPNumericKeypadView m_NumericKeypadView;

		private PPNumericKeypadView m_MessengerKeypadView;

		private TextMeshProUGUI _displayedPWText;

		private DG.Tweening.Sequence currentSequence;

		private bool m_IsRoomComputer;

		private bool m_HasNotifiedClosed;

		protected override bool LocksPlayerControl => true;

		public void SetIsRoomComputer(bool isRoomComputer)
		{
			m_IsRoomComputer = isRoomComputer;
		}

		public override void OnCancel()
		{
			base.OnCancel();
			if (!m_HasNotifiedClosed)
			{
				m_HasNotifiedClosed = true;
				Singleton<PPMainApplication>.Instance?.InteractableManager?.HandleComputerClosed(_ownerID.Id, m_IsRoomComputer);
			}
		}

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			_characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
			_portrait.sprite = _characterSettingManager.GetMessengerPortrait(_ownerID.Id);
			_displayedPWText = _displayedPW.GetComponent<TextMeshProUGUI>();
			currPassword = string.Empty;
			ShowDefaultPasswordHint();
			if (m_KeywordModeUIRoot != null)
			{
				m_KeywordModeUIRoot.SetActive(m_PasswordMode == PasswordInputMode.Keyword);
			}
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			bool flag = pPGameDesignConfig != null && pPGameDesignConfig.SkipComputerLoginAfterSuccess;
			bool num = pPGameDesignConfig != null && pPGameDesignConfig.SkipMessengerLockAfterUnlock;
			if (!HasPassword())
			{
				HideLoginScreenImmediately();
				if (!string.IsNullOrEmpty(_conditionID_hacked))
				{
					storyManager.AddCompletedConditionId(_conditionID_hacked);
				}
			}
			else if (flag && !string.IsNullOrEmpty(_conditionID_hacked) && storyManager.HasCompletedConditionId(_conditionID_hacked))
			{
				HideLoginScreenImmediately();
			}
			if (num && m_IsMessengerLocked && !string.IsNullOrEmpty(m_ConditionId_MessengerUnlocked) && storyManager.HasCompletedConditionId(m_ConditionId_MessengerUnlocked))
			{
				m_IsMessengerLocked = false;
			}
		}

		private void HideLoginScreenImmediately()
		{
			_loginCanvasGroup.alpha = 0f;
			_loginCanvasGroup.interactable = false;
			_loginCanvasGroup.blocksRaycasts = false;
		}

		private void HandleMessengerUnlocked()
		{
			m_IsMessengerLocked = false;
			if (!string.IsNullOrEmpty(m_ConditionId_MessengerUnlocked))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(m_ConditionId_MessengerUnlocked);
			}
			OpenMessenger();
		}

		private bool HasPassword()
		{
			if (m_PasswordMode == PasswordInputMode.NumericKeypad)
			{
				if (m_NumericPasswords != null)
				{
					return m_NumericPasswords.Length != 0;
				}
				return false;
			}
			return !PPKeywordId.IsNullOrEmpty(_password);
		}

		public void UpdateView()
		{
			m_PetCameraManager = Singleton<PPMainApplication>.Instance.PetCameraManager;
			if (m_PetMonitor_Btn != null)
			{
				bool active = string.IsNullOrEmpty(_conditionID_UnlockPetCamera) || Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(_conditionID_UnlockPetCamera);
				m_PetMonitor_Btn.gameObject.SetActive(active);
			}
			if (m_PetCameraManager != null)
			{
				m_PetCameraManager.OnUnreadStatusChanged += UpdatePetMonitorUnreadMark;
				UpdatePetMonitorUnreadMark();
			}
		}

		private void UpdatePetMonitorUnreadMark()
		{
			if (m_PetMonitor_UnreadMark != null)
			{
				m_PetMonitor_UnreadMark.SetActive(m_PetCameraManager != null && m_PetCameraManager.HasUnwatchedVideos);
			}
		}

		protected override void OnDestroy()
		{
			if (m_PetCameraManager != null)
			{
				m_PetCameraManager.OnUnreadStatusChanged -= UpdatePetMonitorUnreadMark;
			}
			if (currentSequence != null && currentSequence.IsActive())
			{
				currentSequence.Kill();
				currentSequence = null;
			}
			base.OnDestroy();
		}

		public void HandleOnPasswordClick()
		{
			if (m_PasswordMode == PasswordInputMode.NumericKeypad)
			{
				ShowNumericKeypad();
			}
			else
			{
				PPMenu.Instance.ShowInvestigationMenu(HandleOnKeywordSelected);
			}
		}

		private void ShowNumericKeypad()
		{
			if (m_NumericKeypadView != null)
			{
				return;
			}
			if (m_NumericKeypadViewPrefab == null)
			{
				PPLog.Error("[PPPageView_ComputerNPC] 密碼輸入方式為數字鍵盤，但沒有指定數字鍵盤視窗 prefab。", this);
				return;
			}
			PPNumericKeypadView pPNumericKeypadView = CreateCanvasView<PPNumericKeypadView>(m_NumericKeypadViewPrefab);
			if (!(pPNumericKeypadView == null))
			{
				m_NumericKeypadView = pPNumericKeypadView;
				pPNumericKeypadView.Setup(m_NumericPasswords, () =>
				{
					m_NumericKeypadView = null;
					LoginSuccess();
				}, () =>
				{
					m_NumericKeypadView = null;
				});
				pPNumericKeypadView.Open();
			}
		}

		protected void HandleOnKeywordSelected(string selectedPW)
		{
			currPassword = selectedPW;
			ShowPasswordText(PPExtension.GetKeywordPasswordMask(selectedPW));
		}

		public void HandleOnLoginClick()
		{
			if (m_PasswordMode == PasswordInputMode.NumericKeypad)
			{
				ShowNumericKeypad();
			}
			else if (currPassword == _password)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_LoginSuccess);
				LoginSuccess();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_LoginFail);
				currPassword = string.Empty;
				ShowIncorrectPasswordMessage();
			}
		}

		private void LoginSuccess()
		{
			FadeOutLoginScreen();
			if (!string.IsNullOrEmpty(_conditionID_hacked))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(_conditionID_hacked);
			}
		}

		public void HandleOnMessengerClick()
		{
			if (m_IsMessengerLocked)
			{
				if (m_MessengerLockViewPrefab != null && m_MessengerLockViewPrefab.GetComponent<PPNumericKeypadView>() != null)
				{
					ShowMessengerKeypad();
					return;
				}
				PPMessengerLockView pPMessengerLockView = CreateCanvasView<PPMessengerLockView>(m_MessengerLockViewPrefab);
				if (pPMessengerLockView != null)
				{
					pPMessengerLockView.Setup(m_MessengerPasswords, HandleMessengerUnlocked);
					pPMessengerLockView.Open();
				}
			}
			else
			{
				OpenMessenger();
			}
		}

		private void ShowMessengerKeypad()
		{
			if (m_MessengerKeypadView != null)
			{
				return;
			}
			PPNumericKeypadView pPNumericKeypadView = CreateCanvasView<PPNumericKeypadView>(m_MessengerLockViewPrefab);
			if (!(pPNumericKeypadView == null))
			{
				m_MessengerKeypadView = pPNumericKeypadView;
				pPNumericKeypadView.Setup(m_MessengerPasswords, () =>
				{
					m_MessengerKeypadView = null;
					HandleMessengerUnlocked();
				}, () =>
				{
					m_MessengerKeypadView = null;
				});
				pPNumericKeypadView.Open();
			}
		}

		private void OpenMessenger()
		{
			PPMessengerView pPMessengerView = CreateCanvasView<PPMessengerView>(_messengerView);
			if (pPMessengerView != null)
			{
				pPMessengerView.UpdateView(_ownerID);
				pPMessengerView.Open();
			}
		}

		public void HandleOnAccessClick()
		{
			CreateCanvasView<PPAccessControlView>(_accessView).Open();
		}

		public void HandleOnResearchLogClick()
		{
			if (!(_researchLogView == null))
			{
				PPResearchLogView pPResearchLogView = CreateCanvasView<PPResearchLogView>(_researchLogView);
				if (pPResearchLogView != null)
				{
					pPResearchLogView.UpdateView();
					pPResearchLogView.Open();
				}
			}
		}

		public void HandleOnClozeNoteClick()
		{
			if (!(_clozeNoteView == null))
			{
				PPClozeNoteView pPClozeNoteView = CreateCanvasView<PPClozeNoteView>(_clozeNoteView);
				if (pPClozeNoteView != null)
				{
					pPClozeNoteView.SetOnRequestCloseHost(OnCancel);
					pPClozeNoteView.UpdateView();
					pPClozeNoteView.Open();
				}
			}
		}

		public void HandleOnPetCameraClick()
		{
			if (!(_petCameraView == null))
			{
				PPPetCameraView pPPetCameraView = CreateCanvasView<PPPetCameraView>(_petCameraView);
				if (pPPetCameraView != null)
				{
					pPPetCameraView.UpdateView();
					pPPetCameraView.Open();
				}
			}
		}

		private void FadeOutLoginScreen()
		{
			StopPasswordFeedback();
			_loginCanvasGroup.DOFade(0f, 0.15f).SetEase(Ease.InOutQuad).OnComplete(() =>
			{
				_loginCanvasGroup.interactable = false;
				_loginCanvasGroup.blocksRaycasts = false;
			});
		}

		private void ShowDefaultPasswordHint()
		{
			StopPasswordFeedback();
			_displayedPW.StringReference = _defaultPasswordHint;
			_displayedPW.enabled = true;
		}

		private void ShowPasswordText(string text)
		{
			StopPasswordFeedback();
			_displayedPW.enabled = false;
			if (_displayedPWText != null)
			{
				_displayedPWText.text = text;
			}
		}

		private void ShowIncorrectPasswordMessage()
		{
			if (_incorrectPasswordHint == null || _incorrectPasswordHint.IsEmpty)
			{
				PPLog.Warning("[PPPageView_ComputerNPC] 沒有指定密碼錯誤提示文字。", this);
				ShowDefaultPasswordHint();
				return;
			}
			ShowPasswordText(_incorrectPasswordHint.GetLocalizedString());
			if (!(_displayedPWText == null))
			{
				currentSequence = PPPasswordFeedbackEffect.PlayShakeFade(_displayedPWText, shakeDuration, shakeStrength, shakeVibrato, fadeDuration, () =>
				{
					currentSequence = null;
					ShowDefaultPasswordHint();
				});
			}
		}

		private void StopPasswordFeedback()
		{
			PPPasswordFeedbackEffect.Stop(currentSequence, _displayedPWText);
			currentSequence = null;
		}

		private T CreateCanvasView<T>(GameObject prefab) where T : CanvasOpenClose
		{
			GameObject gameObject = Object.Instantiate(prefab, (m_SubViewRoot != null) ? m_SubViewRoot : transform);
			if (!gameObject.TryGetComponent<T>(out var component))
			{
				PPLog.Error("[PPPageView_ComputerNPC] Prefab " + prefab.name + " does not contain required component " + typeof(T).Name + ".", prefab);
				Object.Destroy(gameObject);
				return null;
			}
			component.Initialize(_uILayerManager);
			return component;
		}
	}
}
