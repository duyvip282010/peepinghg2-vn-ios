using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMessengerLockView : CanvasOpenClose
	{
		[Header("Settings")]
		[SerializeField]
		private float m_AutoClearDelay = 0.5f;

		[Header("UI References")]
		[SerializeField]
		private MessengerLockSlot[] m_Slots;

		[SerializeField]
		private LButton[] m_DigitButtons;

		[SerializeField]
		private LButton m_ResetButton;

		[SerializeField]
		private LButton m_BackspaceButton;

		[Header("Feedback UIs")]
		[SerializeField]
		private TextMeshProUGUI m_CorrectPasswordText;

		[SerializeField]
		private TextMeshProUGUI m_IncorrectPasswordText;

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
		private EventReference sfxRef_Reset;

		[SerializeField]
		private EventReference sfxRef_Backspace;

		private string[] m_CorrectPasswords;

		private string m_CurrentInput = string.Empty;

		private bool m_IsInputLocked;

		private DG.Tweening.Sequence m_CurrentFeedbackSequence;

		private Action m_OnSuccess;

		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public void Setup(string[] correctPasswords, Action onSuccess)
		{
			m_CorrectPasswords = correctPasswords;
			m_OnSuccess = onSuccess;
			ValidatePasswordLengths();
			ResetInput();
			SetupSlots();
		}

		private void ValidatePasswordLengths()
		{
			if (m_CorrectPasswords == null || m_CorrectPasswords.Length == 0)
			{
				return;
			}
			int length = m_CorrectPasswords[0].Length;
			for (int i = 1; i < m_CorrectPasswords.Length; i++)
			{
				if (m_CorrectPasswords[i].Length != length)
				{
					PPLog.Warning($"[PPMessengerLockView] Passwords at index 0 and {i} have different lengths ({length} vs {m_CorrectPasswords[i].Length}). This might cause UI issues.");
				}
			}
		}

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			for (int i = 0; i < m_DigitButtons.Length; i++)
			{
				if (!(m_DigitButtons[i] == null))
				{
					string digit = GetDigitFromIndex(i);
					m_DigitButtons[i].SetOnClickAction(() =>
					{
						HandleDigitPress(digit);
					});
				}
			}
			if (m_ResetButton != null)
			{
				m_ResetButton.SetOnClickAction(HandleResetPress);
			}
			if (m_BackspaceButton != null)
			{
				m_BackspaceButton.SetOnClickAction(HandleBackspacePress);
			}
			if (m_CorrectPasswordText != null)
			{
				m_CorrectPasswordText.alpha = 0f;
			}
			if (m_IncorrectPasswordText != null)
			{
				m_IncorrectPasswordText.alpha = 0f;
			}
		}

		public override void OnCancel()
		{
			Close();
			UnityEngine.Object.Destroy(gameObject);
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
			int num = ((m_CorrectPasswords != null && m_CorrectPasswords.Length != 0) ? m_CorrectPasswords[0].Length : 0);
			for (int i = 0; i < m_Slots.Length; i++)
			{
				bool active = i < num;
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
			if (!m_IsInputLocked && m_CorrectPasswords != null && m_CorrectPasswords.Length != 0 && m_CurrentInput.Length < m_CorrectPasswords[0].Length)
			{
				m_CurrentInput += digit;
				UpdateDisplay();
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_ButtonPress);
				if (m_CurrentInput.Length == m_CorrectPasswords[0].Length)
				{
					CheckPassword().Forget();
				}
			}
		}

		private void HandleResetPress()
		{
			if (!m_IsInputLocked)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Reset);
				ResetInput();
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

		private void ResetInput()
		{
			m_CurrentInput = string.Empty;
			UpdateDisplay();
		}

		private void UpdateDisplay()
		{
			if (m_CorrectPasswords == null || m_CorrectPasswords.Length == 0)
			{
				return;
			}
			for (int i = 0; i < m_CorrectPasswords[0].Length; i++)
			{
				if (i < m_Slots.Length && m_Slots[i].DigitText != null)
				{
					m_Slots[i].DigitText.text = ((i < m_CurrentInput.Length) ? m_CurrentInput[i].ToString() : string.Empty);
				}
			}
		}

		private async UniTaskVoid CheckPassword()
		{
			m_IsInputLocked = true;
			await UniTask.Delay(100);
			bool flag = false;
			if (m_CorrectPasswords != null)
			{
				string[] correctPasswords = m_CorrectPasswords;
				foreach (string text in correctPasswords)
				{
					if (m_CurrentInput == text)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Success);
				PlayFeedbackEffect(m_CorrectPasswordText);
				await UniTask.Delay(1000);
				m_OnSuccess?.Invoke();
				OnCancel();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Fail);
				PlayFeedbackEffect(m_IncorrectPasswordText);
				await UniTask.Delay((int)(m_AutoClearDelay * 1000f));
				ResetInput();
				m_IsInputLocked = false;
			}
		}

		private void PlayFeedbackEffect(TextMeshProUGUI textTarget)
		{
			if (!(textTarget == null))
			{
				if (m_CurrentFeedbackSequence != null && m_CurrentFeedbackSequence.IsActive())
				{
					m_CurrentFeedbackSequence.Kill();
				}
				textTarget.alpha = 1f;
				textTarget.transform.localPosition = Vector3.zero;
				m_CurrentFeedbackSequence = DOTween.Sequence();
				m_CurrentFeedbackSequence.Append(textTarget.transform.DOShakePosition(shakeDuration, new Vector3(shakeStrength, 0f, 0f), shakeVibrato));
				m_CurrentFeedbackSequence.Append(textTarget.DOFade(0f, fadeDuration));
				m_CurrentFeedbackSequence.OnComplete(() =>
				{
					textTarget.transform.localPosition = Vector3.zero;
				});
			}
		}
	}
}
