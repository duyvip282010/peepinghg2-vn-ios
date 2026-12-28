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
	public class PPPageView_DigitalLock : PPPageViewBase
	{
		[Header("Settings")]
		[SerializeField]
		private string m_CorrectPassword;

		[SerializeField]
		private float m_AutoClearDelay = 0.5f;

		[Header("UI References")]
		[SerializeField]
		private DigitalLockSlot[] m_Slots;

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

		private string m_CurrentInput = string.Empty;

		private bool m_IsInputLocked;

		private DG.Tweening.Sequence m_CurrentFeedbackSequence;

		private const string ANIM_STATE_DEFAULT = "Default";

		private const string ANIM_STATE_FOCUS = "Focus";

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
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

		public void UpdateView()
		{
			ResetInput();
			SetupSlots();
		}

		protected override void OnOpening()
		{
			base.OnOpening();
			UpdateUnderlineAnimations();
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
			int num = ((!string.IsNullOrEmpty(m_CorrectPassword)) ? m_CorrectPassword.Length : 0);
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
			UpdateUnderlineAnimations();
		}

		private void HandleDigitPress(string digit)
		{
			if (!m_IsInputLocked && m_CurrentInput.Length < m_CorrectPassword.Length)
			{
				m_CurrentInput += digit;
				UpdateDisplay();
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_ButtonPress);
				if (m_CurrentInput.Length == m_CorrectPassword.Length)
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
			for (int i = 0; i < m_CorrectPassword.Length; i++)
			{
				if (i < m_Slots.Length && m_Slots[i].DigitText != null)
				{
					m_Slots[i].DigitText.text = ((i < m_CurrentInput.Length) ? m_CurrentInput[i].ToString() : string.Empty);
				}
			}
			UpdateUnderlineAnimations();
		}

		private void UpdateUnderlineAnimations()
		{
			if (m_Slots == null)
			{
				return;
			}
			int num = ((!string.IsNullOrEmpty(m_CorrectPassword)) ? m_CorrectPassword.Length : 0);
			for (int i = 0; i < m_Slots.Length; i++)
			{
				Animator underlineAnimator = m_Slots[i].UnderlineAnimator;
				if (!(underlineAnimator == null) && underlineAnimator.gameObject.activeInHierarchy)
				{
					string stateName = "Default";
					if (i < num && !m_IsInputLocked && i == m_CurrentInput.Length)
					{
						stateName = "Focus";
					}
					if (!underlineAnimator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
					{
						underlineAnimator.Play(stateName, 0, 0f);
					}
				}
			}
		}

		private async UniTaskVoid CheckPassword()
		{
			m_IsInputLocked = true;
			UpdateUnderlineAnimations();
			await UniTask.Delay(100);
			if (m_CurrentInput == m_CorrectPassword)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Success);
				PlayFeedbackEffect(m_CorrectPasswordText);
				await UniTask.Delay(1000);
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId("unlocked_manager_room");
				Singleton<PPMainApplication>.Instance.StartDialogue("waypoint_Office_to_ManagerRoom");
				OnCancel();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(sfxRef_Fail);
				PlayFeedbackEffect(m_IncorrectPasswordText);
				await UniTask.Delay((int)(m_AutoClearDelay * 1000f));
				m_IsInputLocked = false;
				ResetInput();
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
