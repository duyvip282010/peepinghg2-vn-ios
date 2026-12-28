using System.Collections;
using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPageView_Elevator : PPPageViewBase, IPPPageView_ElevatorFloorButtonItemDelegate
	{
		[Header("螢幕內資訊 UI")]
		[SerializeField]
		private CanvasGroup m_ScreenFloorCanvasGroup;

		[SerializeField]
		private CanvasGroup m_ScreenPasswordCanvasGroup;

		[SerializeField]
		private CanvasGroup m_ScreenNoAuthCanvasGroup;

		[Header("上下樓與按鈕 UI")]
		[SerializeField]
		private Color[] m_FloorTextColors;

		[SerializeField]
		private List<PPPageView_ElevatorFloorButtonItem> m_FloorButtonItems;

		[SerializeField]
		private TMP_Text m_FloorText;

		[SerializeField]
		private Image m_FloorImage;

		[SerializeField]
		private Sprite[] m_FloorSprites;

		[Header("密碼輸入 UI")]
		[SerializeField]
		private TMP_Text m_PasswordText;

		[SerializeField]
		private TMP_Text m_PasswordErrorText;

		private string m_CurrentPassword = "";

		private const float PASSWORD_INPUT_DURATION = 5f;

		private const string SECRET_PASSWORD = "114514";

		private const string SECRET_PASSWORD_TRIGGER_ID = "Elevator_Password_Success";

		private float m_PasswordInputTimer;

		private bool m_IsPasswordInputActive;

		private bool m_IsPasswordError;

		[Header("根據不同的遊戲階段，阻擋玩家不能進去某些樓層的對話")]
		[Header("第一次只能去 3F 的對話")]
		[SerializeField]
		private DialogueTree m_FirstTimeGoTo3FBlockDialogue;

		[Header("還沒有權限進去 4F 的對話")]
		[SerializeField]
		private DialogueTree m_NoAuthTo4FDialogue;

		[Header("還沒有權限進去 5F 的對話")]
		[SerializeField]
		private DialogueTree m_NoAuthTo5FDialogue;

		[Header("電梯駭入（電梯性愛）")]
		[Tooltip("駭入裝置＋量子糾纏裝置面板（elevator-page-view 的 hack-panel）。選填：first-time 電梯頁沒有這塊，留空即可。")]
		[SerializeField]
		private PPPageView_ElevatorHackPanel m_HackPanel;

		private PPSimpleEvent m_OnTeleportComplete;

		private PPSimpleEvent m_OnShowComplete;

		private PPSimpleEvent m_OnCancel;

		private bool m_HasCustomDuration;

		private float m_CustomDuration = 0.5f;

		private bool m_CanClickFloorButton = true;

		private bool m_IsTeleporting;

		private bool m_IsHacking;

		private bool m_IsHackStartPending;

		private const float BELT_LONG_PRESS_DURATION = 2f;

		private bool m_IsBeltPressed;

		private float m_BeltPressTimer;

		private int m_CurrentFloor;

		[SerializeField]
		private PPPageView_ElevatorInputType m_InputType;

		[Header("音效")]
		[Tooltip("電梯運行的音效。會交給傳送流程在轉場淡出開始的瞬間播放，而不是在頁面開啟／關閉時播（那兩個時機跟電梯實際移動的時間點對不上）。")]
		[SerializeField]
		private EventReference m_SfxRef_ElevatorTeleport;

		[Tooltip("長按腰帶成功、切入密碼模式那一瞬間的音效。")]
		[SerializeField]
		private EventReference m_SfxRef_PasswordEnter;

		[Tooltip("密碼模式下，每按一顆樓層鈕當數字鍵輸入時的音效。")]
		[SerializeField]
		private EventReference m_SfxRef_PasswordInput;

		[Tooltip("密碼輸滿 6 碼但不正確時的音效。與錯誤閃爍動畫同時播放。")]
		[SerializeField]
		private EventReference m_SfxRef_PasswordError;

		[Tooltip("密碼正確時的音效。在觸發 Elevator_Password_Success 之前播放。")]
		[SerializeField]
		private EventReference m_SfxRef_PasswordSuccess;

		[Tooltip("按下「開始駭入」時的音效。播完（FMOD 回報停止）才關頁、開 H 樹，等待期間電梯頁所有輸入（含 ESC）都鎖住。留空＝立刻開始。")]
		[SerializeField]
		private EventReference m_SfxRef_HackStart;

		public bool HasCustomDuration => m_HasCustomDuration;

		public float CustomDuration => m_CustomDuration;

		public EventReference ElevatorTeleportSfx => m_SfxRef_ElevatorTeleport;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_CanClickFloorButton = true;
			m_FloorButtonItems.ForEach((PPPageView_ElevatorFloorButtonItem item) =>
			{
				item.Init(this);
			});
			PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
			m_CurrentFloor = gameModel.CurrentLocationFloor;
			m_FloorText.text = ((gameModel.CurrentLocationType == PPLocationType.B1_Laundry) ? "B1" : m_CurrentFloor.ToString());
			m_InputType = PPPageView_ElevatorInputType.Elevator;
			m_IsPasswordInputActive = false;
			m_PasswordInputTimer = 0f;
			if (m_HackPanel != null)
			{
				m_HackPanel.Init(this);
			}
		}

		public void UpdateView(PPSimpleEvent onTeleportComplete, PPSimpleEvent onShowComplete, bool hasCustomDuration = false, float customDuration = 0.5f, PPSimpleEvent onCancel = null)
		{
			m_OnTeleportComplete = onTeleportComplete;
			m_OnShowComplete = onShowComplete;
			m_HasCustomDuration = hasCustomDuration;
			m_CustomDuration = customDuration;
			m_OnCancel = onCancel;
		}

		private void Update()
		{
			if (m_IsPasswordInputActive)
			{
				m_PasswordInputTimer -= Time.deltaTime;
				if (m_PasswordInputTimer <= 0f)
				{
					ExitPasswordInputMode();
				}
			}
			if (m_IsBeltPressed)
			{
				m_BeltPressTimer += Time.deltaTime;
				if (m_BeltPressTimer >= 2f)
				{
					m_IsBeltPressed = false;
					m_BeltPressTimer = 0f;
					EnterPasswordInputMode();
				}
			}
		}

		private void UpdateFloorButtonEnable(bool isCanClick)
		{
			m_CanClickFloorButton = isCanClick;
		}

		public void ShowElevatorTeleportAnim()
		{
			m_IsTeleporting = true;
			if (m_HackPanel != null)
			{
				m_HackPanel.SetLocked(isLocked: true);
			}
			m_FloorImage.gameObject.SetActive(value: true);
		}

		public bool CanHackNow()
		{
			if (!m_CanClickFloorButton || m_IsTeleporting || m_IsHacking)
			{
				return false;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance != null && instance.SaveLoadManager != null)
			{
				return instance.SaveLoadManager.CanSaveNow;
			}
			return false;
		}

		public void StartHack(string storyId)
		{
			if (CanHackNow() && !string.IsNullOrEmpty(storyId))
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				m_IsHacking = true;
				UpdateFloorButtonEnable(isCanClick: false);
				if (m_HackPanel != null)
				{
					m_HackPanel.SetLocked(isLocked: true);
				}
				instance.GameManager.ElevatorHackOriginLocation = instance.GameManager.GameModel.CurrentLocationType;
				if (!TryPlayHackStartSfx(out var instance2, out var timeout))
				{
					EnterHackStory(storyId);
					return;
				}
				m_IsHackStartPending = true;
				StartCoroutine(WaitHackStartSfxThenEnter(instance2, timeout, storyId));
			}
		}

		private bool TryPlayHackStartSfx(out EventInstance instance, out float timeout)
		{
			instance = default;
			timeout = 0f;
			if (m_SfxRef_HackStart.IsNull)
			{
				return false;
			}
			instance = Singleton<PPMainApplication>.Instance.AudioManager.CreateAudio(m_SfxRef_HackStart);
			if (!instance.isValid())
			{
				return false;
			}
			instance.getDescription(out var description);
			description.getLength(out var length);
			instance.start();
			instance.release();
			if (length <= 0)
			{
				PPLog.Warning("[Elevator] 駭入啟動音的 event 長度是 0（instrument 不在 timeline 上？），不等音效、直接開始駭入");
				return false;
			}
			timeout = (float)length / 1000f + 1f;
			return true;
		}

		private IEnumerator WaitHackStartSfxThenEnter(EventInstance instance, float timeout, string storyId)
		{
			float elapsed = 0f;
			PLAYBACK_STATE state;
			while (elapsed < timeout && instance.getPlaybackState(out state) == RESULT.OK && state != PLAYBACK_STATE.STOPPED)
			{
				elapsed += Time.unscaledDeltaTime;
				yield return null;
			}
			m_IsHackStartPending = false;
			EnterHackStory(storyId);
		}

		private void EnterHackStory(string storyId)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			m_OnShowComplete?.Invoke();
			base.OnCancel();
			instance.StartDialogue(storyId);
		}

		private void TeleportTo(PPLocationType locationType)
		{
			ShowElevatorTeleportAnim();
			PPLocationModel locationModel = Singleton<PPMainApplication>.Instance.InteractableManager.GetLocationModel(locationType);
			if (locationModel == null)
			{
				PPLog.Error($"電梯切換到場景 {locationType} 沒有對應的 model，請檢查劇情設定");
				return;
			}
			Vector3 localPosition = locationModel.EntranceTransform.localPosition;
			Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(locationType, localPosition, HandleTransitionTeleportComplete, HandleTransitionShowComplete, m_HasCustomDuration, m_CustomDuration, TeleportSfxMode.Custom, m_SfxRef_ElevatorTeleport);
		}

		public void HandleBackButtonClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			if (!m_IsHackStartPending)
			{
				base.OnCancel();
				if (!m_IsTeleporting && !m_IsHacking)
				{
					m_OnCancel?.Invoke();
				}
			}
		}

		public void HandleTransitionTeleportComplete()
		{
			m_OnTeleportComplete?.Invoke();
			base.OnCancel();
		}

		public void HandleTransitionShowComplete()
		{
			m_OnShowComplete?.Invoke();
			gameObject.SetActive(value: false);
		}

		public void OnFloorButtonClick(PPLocationType locationType, string triggerId)
		{
			if (!m_CanClickFloorButton)
			{
				return;
			}
			if (IsInputPassword())
			{
				CheckUpdatePassword(locationType);
				return;
			}
			if (locationType.GetLocationFloor() >= m_CurrentFloor)
			{
				m_FloorImage.sprite = m_FloorSprites[0];
			}
			else
			{
				m_FloorImage.sprite = m_FloorSprites[1];
			}
			m_FloorButtonItems.ForEach((PPPageView_ElevatorFloorButtonItem item) =>
			{
				item.HandleSelected(locationType);
			});
			UpdateFloorButtonEnable(isCanClick: false);
			Singleton<PPMainApplication>.Instance.TriggerStoryByTriggerId(triggerId, () =>
			{
				UpdateFloorButtonEnable(isCanClick: true);
			});
		}

		public void Handle5FButtonClick()
		{
			if (m_CanClickFloorButton)
			{
				UpdateFloorButtonEnable(isCanClick: false);
				if (IsInputPassword())
				{
					CheckUpdatePassword(PPLocationType.F5_BossRoom);
					UpdateFloorButtonEnable(isCanClick: true);
				}
				else
				{
					StartDialogue(m_NoAuthTo5FDialogue);
					UpdateScreenInfo(m_ScreenNoAuthCanvasGroup);
				}
			}
		}

		public void HandleFirstTimeGoTo3FOtherButtonClick()
		{
			StartDialogue(m_FirstTimeGoTo3FBlockDialogue);
			UpdateFloorButtonEnable(isCanClick: true);
		}

		private void StartDialogue(DialogueTree dialogueTree)
		{
			Singleton<PPMainApplication>.Instance.StartDialogue(dialogueTree.name);
		}

		public void ShowNoAuthScreen()
		{
			UpdateScreenInfo(m_ScreenNoAuthCanvasGroup);
		}

		private void UpdateScreenInfo(CanvasGroup toCanvasGroup, CanvasGroup fromCanvasGroup = null, bool autoBackFloorScreen = true)
		{
			if (fromCanvasGroup == null)
			{
				fromCanvasGroup = m_ScreenFloorCanvasGroup;
			}
			DG.Tweening.Sequence s = DOTween.Sequence();
			s.Append(fromCanvasGroup.DOFade(0f, 0.2f)).Append(toCanvasGroup.DOFade(1f, 0.2f));
			if (autoBackFloorScreen)
			{
				s.AppendInterval(2f).Append(toCanvasGroup.DOFade(0f, 0.2f)).Append(fromCanvasGroup.DOFade(1f, 0.2f));
			}
			s.AppendCallback(() =>
			{
				UpdateFloorButtonEnable(isCanClick: true);
			}).Play();
		}

		private void CheckUpdatePassword(PPLocationType locationType)
		{
			if (IsInputPassword() && !m_IsPasswordError)
			{
				m_PasswordInputTimer = 5f;
				m_CurrentPassword += locationType.GetLocationFloor();
				m_PasswordText.text = m_CurrentPassword;
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_PasswordInput);
				if (m_CurrentPassword == "114514")
				{
					OnPasswordInputSuccess();
				}
				else if (m_CurrentPassword.Length >= "114514".Length)
				{
					PlayPasswordErrorAnimation();
				}
			}
		}

		private bool IsInputPassword()
		{
			return m_InputType == PPPageView_ElevatorInputType.Password;
		}

		private void PlayPasswordErrorAnimation()
		{
			m_IsPasswordError = true;
			m_IsPasswordInputActive = false;
			Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_PasswordError);
			m_PasswordErrorText.gameObject.SetActive(value: true);
			m_CurrentPassword = "";
			m_PasswordText.text = "";
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			for (int i = 0; i < 3; i++)
			{
				sequence.Append(m_PasswordErrorText.DOFade(0f, 0.2f));
				sequence.AppendInterval(0.1f);
				sequence.Append(m_PasswordErrorText.DOFade(1f, 0.2f));
			}
			sequence.OnComplete(() =>
			{
				m_PasswordErrorText.gameObject.SetActive(value: false);
				m_PasswordText.text = "---";
				m_IsPasswordError = false;
				m_IsPasswordInputActive = true;
				m_PasswordInputTimer = 5f;
			});
		}

		private void OnPasswordInputSuccess()
		{
			Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_PasswordSuccess);
			m_IsPasswordInputActive = false;
			m_PasswordInputTimer = 0f;
			UpdateFloorButtonEnable(isCanClick: false);
			if (!Singleton<PPMainApplication>.Instance.TriggerStoryByTriggerId("Elevator_Password_Success", () =>
			{
				ExitPasswordInputMode();
			}))
			{
				PPLog.Warning("電梯密碼輸入成功，但 trigger id Elevator_Password_Success 在此次 event 中沒有對應的 story，請檢查事件設定表");
			}
		}

		private void ExitPasswordInputMode()
		{
			m_IsPasswordInputActive = false;
			m_PasswordInputTimer = 0f;
			m_InputType = PPPageView_ElevatorInputType.Elevator;
			m_CurrentPassword = "";
			UpdateScreenInfo(m_ScreenFloorCanvasGroup, m_ScreenPasswordCanvasGroup, autoBackFloorScreen: false);
		}

		public void HandleBeltPointerDown()
		{
			if (m_InputType != PPPageView_ElevatorInputType.Password && !m_IsHacking)
			{
				m_IsBeltPressed = true;
				m_BeltPressTimer = 0f;
			}
		}

		public void HandleBeltPointerUp()
		{
			m_IsBeltPressed = false;
			m_BeltPressTimer = 0f;
		}

		private void EnterPasswordInputMode()
		{
			if (m_InputType != PPPageView_ElevatorInputType.Password)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SfxRef_PasswordEnter);
				m_InputType = PPPageView_ElevatorInputType.Password;
				m_PasswordText.text = "---";
				m_CurrentPassword = "";
				m_IsPasswordInputActive = true;
				m_PasswordInputTimer = 5f;
				UpdateScreenInfo(m_ScreenPasswordCanvasGroup, m_ScreenFloorCanvasGroup, autoBackFloorScreen: false);
			}
		}
	}
}
