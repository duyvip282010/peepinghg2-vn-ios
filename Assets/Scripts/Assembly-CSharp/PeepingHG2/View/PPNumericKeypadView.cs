using System;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Serialization;

namespace PeepingHG2.View
{
	public class PPNumericKeypadView : CanvasOpenClose
	{
		[Header("Settings")]
		[Tooltip("可輸入的最大位數。設為 0 時自動取最長的正確答案長度。")]
		[SerializeField]
		private int m_MaxLength;

		[Tooltip("答錯後鎖定輸入的時間。時間到就解鎖，但錯誤提示文字會繼續淡出。")]
		[SerializeField]
		private float m_ErrorInputLockDuration = 1f;

		[Tooltip("答對後過多久關閉鍵盤（等成功演出播完）。")]
		[SerializeField]
		private float m_SuccessDelay = 1f;

		[Header("UI References")]
		[Tooltip("（選填）逐格顯示用的欄位。沒有指定時改用 m_InputText 顯示整串。")]
		[SerializeField]
		private NumericKeypadSlot[] m_Slots;

		[Tooltip("（選填）整串顯示用的文字，沒有使用 m_Slots 時必填。")]
		[SerializeField]
		private TextMeshProUGUI m_InputText;

		[Tooltip("數字鍵，索引對應 0~9，第 10、11 個為 * 與 #。")]
		[SerializeField]
		private LButton[] m_DigitButtons;

		[SerializeField]
		private LButton m_BackspaceButton;

		[SerializeField]
		private LButton m_ClearButton;

		[SerializeField]
		private LButton m_ConfirmButton;

		[Tooltip("（選填）第二顆確認鍵，例如畫面上的「登入」按鈕，效果與確認鍵相同。")]
		[SerializeField]
		private LButton m_SecondaryConfirmButton;

		[SerializeField]
		private LButton m_CloseButton;

		[Header("Feedback UIs")]
		[Tooltip("答對／答錯時取代輸入內容顯示的訊息文字，要蓋在輸入欄的位置上。字型與大小直接改這顆 TMP。")]
		[FormerlySerializedAs("m_IncorrectPasswordText")]
		[SerializeField]
		private TextMeshProUGUI m_ScreenMessageText;

		[Tooltip("答對時顯示的訊息。")]
		[SerializeField]
		private LocalizedString m_CorrectMessage;

		[Tooltip("答錯時顯示的訊息。")]
		[SerializeField]
		private LocalizedString m_IncorrectMessage;

		[Tooltip("答對訊息的顏色。")]
		[SerializeField]
		private Color m_CorrectMessageColor = Color.white;

		[Tooltip("答錯訊息的顏色。")]
		[SerializeField]
		private Color m_IncorrectMessageColor = Color.red;

		[Header("Feedback Effects")]
		[SerializeField]
		private float shakeDuration = 0.5f;

		[SerializeField]
		private float shakeStrength = 20f;

		[SerializeField]
		private int shakeVibrato = 10;

		[SerializeField]
		private float fadeDuration = 1f;

		[Header("SFX")]
		[SerializeField]
		private EventReference sfxRef_ButtonPress;

		[SerializeField]
		private EventReference sfxRef_Success;

		[SerializeField]
		private EventReference sfxRef_Fail;

		[SerializeField]
		private EventReference sfxRef_Clear;

		[SerializeField]
		private EventReference sfxRef_Backspace;

		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		private string[] m_CorrectPasswords;

		private string m_CurrentInput = string.Empty;

		private int m_InputLimit;

		private bool m_IsInputLocked;

		private bool m_IsLiveInputMode;

		private Action<string> m_OnInputChanged;

		private Action<string> m_OnConfirm;

		private bool m_IsScreenMessageShowing;

		private DG.Tweening.Sequence m_CurrentFeedbackSequence;

		private Action m_OnSuccess;

		private Action m_OnCancel;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public void Setup(string[] correctPasswords, Action onSuccess, Action onCancel = null)
		{
			m_CorrectPasswords = correctPasswords;
			m_OnSuccess = onSuccess;
			m_OnCancel = onCancel;
			m_IsInputLocked = false;
			m_IsLiveInputMode = false;
			m_OnInputChanged = null;
			m_OnConfirm = null;
			m_InputLimit = ((m_MaxLength > 0) ? m_MaxLength : GetLongestPasswordLength());
			if (m_InputLimit <= 0)
			{
				PPLog.Warning("[PPNumericKeypadView] 沒有可用的正確答案，鍵盤將無法輸入。", this);
			}
			ResetInput();
			SetupSlots();
		}

		public void SetupAsLiveInput(int maxLength, Action<string> onInputChanged, Action<string> onConfirm, Action onCancel = null)
		{
			m_CorrectPasswords = null;
			m_OnSuccess = null;
			m_OnCancel = onCancel;
			m_IsInputLocked = false;
			m_IsLiveInputMode = true;
			m_OnInputChanged = onInputChanged;
			m_OnConfirm = onConfirm;
			m_InputLimit = maxLength;
			if (m_InputLimit <= 0)
			{
				PPLog.Warning("[PPNumericKeypadView] 可輸入位數為 0，鍵盤將無法輸入。", this);
			}
			ResetInput();
			SetupSlots();
		}

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			int num = 0;
			while (m_DigitButtons != null && num < m_DigitButtons.Length)
			{
				if (!(m_DigitButtons[num] == null))
				{
					string digit = GetDigitFromIndex(num);
					m_DigitButtons[num].SetOnClickAction(() =>
					{
						HandleDigitPress(digit);
					});
				}
				num++;
			}
			if (m_BackspaceButton != null)
			{
				m_BackspaceButton.SetOnClickAction(HandleBackspacePress);
			}
			if (m_ClearButton != null)
			{
				m_ClearButton.SetOnClickAction(HandleClearPress);
			}
			if (m_ConfirmButton != null)
			{
				m_ConfirmButton.SetOnClickAction(HandleConfirmPress);
			}
			if (m_SecondaryConfirmButton != null)
			{
				m_SecondaryConfirmButton.SetOnClickAction(HandleConfirmPress);
			}
			if (m_CloseButton != null)
			{
				m_CloseButton.SetOnClickAction(OnCancel);
			}
			if (m_ScreenMessageText != null)
			{
				m_ScreenMessageText.alpha = 0f;
			}
		}

		public override void OnCancel()
		{
			if (!m_IsInputLocked)
			{
				Action onCancel = m_OnCancel;
				CloseSelf();
				onCancel?.Invoke();
			}
		}

		protected override void OnDestroy()
		{
			if (m_CurrentFeedbackSequence != null && m_CurrentFeedbackSequence.IsActive())
			{
				m_CurrentFeedbackSequence.Kill();
				m_CurrentFeedbackSequence = null;
			}
			base.OnDestroy();
		}

		private void CloseSelf()
		{
			m_OnSuccess = null;
			m_OnCancel = null;
			m_OnConfirm = null;
			m_OnInputChanged = null;
			Close();
			UnityEngine.Object.Destroy(gameObject);
		}

		private int GetLongestPasswordLength()
		{
			if (m_CorrectPasswords == null)
			{
				return 0;
			}
			int num = 0;
			string[] correctPasswords = m_CorrectPasswords;
			foreach (string text in correctPasswords)
			{
				if (!string.IsNullOrEmpty(text) && text.Length > num)
				{
					num = text.Length;
				}
			}
			return num;
		}

		private string GetDigitFromIndex(int index)
		{
			if (index < 10)
			{
				return index.ToString();
			}
			return index switch
			{
				10 => "*", 
				11 => "#", 
				_ => string.Empty, 
			};
		}

		private void SetupSlots()
		{
			if (m_Slots == null)
			{
				return;
			}
			for (int i = 0; i < m_Slots.Length; i++)
			{
				bool active = i < m_InputLimit;
				if (m_Slots[i].Underline != null)
				{
					m_Slots[i].Underline.SetActive(active);
				}
				if (m_Slots[i].DigitText != null)
				{
					m_Slots[i].DigitText.gameObject.SetActive(active);
					m_Slots[i].DigitText.text = string.Empty;
				}
			}
		}

		private void HandleDigitPress(string digit)
		{
			if (!m_IsInputLocked && m_CurrentInput.Length < m_InputLimit)
			{
				m_CurrentInput += digit;
				UpdateDisplay();
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_ButtonPress);
			}
		}

		private void HandleBackspacePress()
		{
			if (!m_IsInputLocked && m_CurrentInput.Length != 0)
			{
				m_CurrentInput = m_CurrentInput.Substring(0, m_CurrentInput.Length - 1);
				UpdateDisplay();
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Backspace);
			}
		}

		private void HandleClearPress()
		{
			if (!m_IsInputLocked && m_CurrentInput.Length != 0)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Clear);
				ResetInput();
			}
		}

		private void HandleConfirmPress()
		{
			if (!m_IsInputLocked && m_CurrentInput.Length != 0)
			{
				if (m_IsLiveInputMode)
				{
					string currentInput = m_CurrentInput;
					Action<string> onConfirm = m_OnConfirm;
					CloseSelf();
					onConfirm?.Invoke(currentInput);
				}
				else
				{
					CheckPassword().Forget();
				}
			}
		}

		private void ResetInput()
		{
			m_CurrentInput = string.Empty;
			UpdateDisplay();
		}

		private void UpdateDisplay()
		{
			ClearScreenMessage();
			RefreshInputTexts();
			if (m_IsLiveInputMode)
			{
				m_OnInputChanged?.Invoke(m_CurrentInput);
			}
		}

		private void RefreshInputTexts()
		{
			if (m_InputText != null)
			{
				m_InputText.text = m_CurrentInput;
			}
			if (m_Slots == null)
			{
				return;
			}
			for (int i = 0; i < m_Slots.Length; i++)
			{
				if (!(m_Slots[i].DigitText == null))
				{
					m_Slots[i].DigitText.text = ((i < m_CurrentInput.Length) ? m_CurrentInput[i].ToString() : string.Empty);
				}
			}
		}

		private void ShowScreenMessage(LocalizedString message, Color color)
		{
			m_CurrentInput = string.Empty;
			RefreshInputTexts();
			if (m_ScreenMessageText == null)
			{
				return;
			}
			if (message == null || message.IsEmpty)
			{
				PPLog.Warning("[PPNumericKeypadView] 沒有指定要顯示的訊息文字。", this);
				return;
			}
			m_ScreenMessageText.text = message.GetLocalizedString();
			m_ScreenMessageText.color = color;
			m_IsScreenMessageShowing = true;
			m_CurrentFeedbackSequence = PPPasswordFeedbackEffect.PlayShakeFade(m_ScreenMessageText, shakeDuration, shakeStrength, shakeVibrato, fadeDuration, () =>
			{
				m_CurrentFeedbackSequence = null;
				m_IsScreenMessageShowing = false;
			});
		}

		private void ClearScreenMessage()
		{
			if (m_IsScreenMessageShowing)
			{
				m_IsScreenMessageShowing = false;
				PPPasswordFeedbackEffect.Stop(m_CurrentFeedbackSequence, m_ScreenMessageText, 0f);
				m_CurrentFeedbackSequence = null;
			}
		}

		private async UniTaskVoid CheckPassword()
		{
			m_IsInputLocked = true;
			CancellationToken cancellationToken = this.GetCancellationTokenOnDestroy();
			await UniTask.Delay(100, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			if (IsCorrect(m_CurrentInput))
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Success);
				ShowScreenMessage(m_CorrectMessage, m_CorrectMessageColor);
				await UniTask.Delay((int)(m_SuccessDelay * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				Action onSuccess = m_OnSuccess;
				CloseSelf();
				onSuccess?.Invoke();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Fail);
				ShowScreenMessage(m_IncorrectMessage, m_IncorrectMessageColor);
				await UniTask.Delay((int)(m_ErrorInputLockDuration * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				m_IsInputLocked = false;
			}
		}

		private bool IsCorrect(string input)
		{
			if (m_CorrectPasswords == null)
			{
				return false;
			}
			string[] correctPasswords = m_CorrectPasswords;
			foreach (string text in correctPasswords)
			{
				if (!string.IsNullOrEmpty(text) && input == text.Trim())
				{
					return true;
				}
			}
			return false;
		}
	}
}
