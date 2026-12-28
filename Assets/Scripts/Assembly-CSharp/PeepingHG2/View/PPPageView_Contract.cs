using System;
using System.Globalization;
using System.Text;
using Common.Utilities;
using DG.Tweening;
using LuXuan.Localization;
using LuXuan.PopupWindow;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.HUD;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_Contract : PPPageViewBase
	{
		[SerializeField]
		private Animator m_ContractAnimator;

		[SerializeField]
		private string m_SignAnimation = "contract-sign";

		[SerializeField]
		private string m_ShowAnimation = "contract-show";

		[SerializeField]
		private string m_SignStandbyAnimation = "contract-sign-start";

		[Space]
		[SerializeField]
		[ParamLabel("輸入角色名稱的欄位")]
		private TMP_InputField m_CharacterNameInputField;

		[SerializeField]
		private LButton m_ConfirmButton;

		[SerializeField]
		[ParamLabel("條款勾選框")]
		private LToggle[] m_AgreeToggles;

		[Space]
		[SerializeField]
		[ParamLabel("名稱收集特效的文字樣式")]
		private string m_CollectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		[ParamLabel("名稱收集特效的字體大小")]
		private float m_CollectEffectFontSize = 30f;

		[SerializeField]
		[ParamLabel("按下確認後幾秒播放名稱收集特效")]
		private float m_CollectEffectDelay = 3f;

		[SerializeField]
		[ParamLabel("按下確認後幾秒更新名稱並關閉頁面")]
		private float m_ConfirmDelay = 4f;

		private PPSimpleEvent m_OnConfirm;

		private bool m_HasPlayedSignStandby;

		private bool m_Confirming;

		private bool[] m_Agreed;

		private bool m_AgreeCheckEnabled;

		private const int k_MaxNameUnitLength = 16;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_CharacterNameInputField.text = "";
			m_HasPlayedSignStandby = false;
			m_Confirming = false;
			ResetAgreeToggles();
			RefreshConfirmButton(m_CharacterNameInputField.text);
		}

		private void ResetAgreeToggles()
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			m_AgreeCheckEnabled = pPGameDesignConfig == null || pPGameDesignConfig.EnableContractAgreeCheckboxes;
			int num = ((m_AgreeToggles != null) ? m_AgreeToggles.Length : 0);
			m_Agreed = new bool[num];
			for (int i = 0; i < num; i++)
			{
				LToggle lToggle = m_AgreeToggles[i];
				if (lToggle == null)
				{
					continue;
				}
				lToggle.gameObject.SetActive(m_AgreeCheckEnabled);
				if (m_AgreeCheckEnabled)
				{
					int index = i;
					lToggle.Switch(isOn: false, notifyEvent: false, playAudio: false, instantTransition: true);
					lToggle.SetOnSwitchAction((bool isOn) =>
					{
						m_Agreed[index] = isOn;
					});
				}
			}
		}

		private bool AreAllTermsAgreed()
		{
			if (!m_AgreeCheckEnabled || m_Agreed == null)
			{
				return true;
			}
			for (int i = 0; i < m_Agreed.Length; i++)
			{
				if (!m_Agreed[i] && m_AgreeToggles[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		private void ShowAgreeHintPopup()
		{
			PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), null);
			PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(PPExtension.GetUILocalizedString("TakeAction"), PPExtension.GetUILocalizedString("Contract_Agree_Hint_Message"), null, new PopupWindowButtonSetting[1] { popupWindowButtonSetting }, 0);
			Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
		}

		public override void OpenPage()
		{
			base.OpenPage();
			m_ContractAnimator.Play(m_ShowAnimation);
		}

		public void UpdateView(PPSimpleEvent onConfirm)
		{
			m_OnConfirm = onConfirm;
		}

		public void HandleInputFieldValueChanged(string text)
		{
			TryPlaySignStandby();
			RefreshConfirmButton(text);
		}

		public void HandleInputFieldClicked()
		{
			TryPlaySignStandby();
		}

		private void TryPlaySignStandby()
		{
			if (!m_HasPlayedSignStandby && !(m_ContractAnimator == null) && !string.IsNullOrEmpty(m_SignStandbyAnimation))
			{
				m_HasPlayedSignStandby = true;
				m_ContractAnimator.Play(m_SignStandbyAnimation);
			}
		}

		public void HandleInputFieldEndEdit(string text)
		{
			RefreshConfirmButton(ApplyNameLimit());
		}

		public void HandleInputFieldSubmit(string text)
		{
			if (!m_Confirming)
			{
				if (string.IsNullOrEmpty(ApplyNameLimit()))
				{
					m_CharacterNameInputField.ActivateInputField();
				}
				else
				{
					HandleConfirm();
				}
			}
		}

		private string ApplyNameLimit()
		{
			string text = m_CharacterNameInputField.text;
			string text2 = LimitNameLength(text);
			if (!string.Equals(text2, text, StringComparison.Ordinal))
			{
				m_CharacterNameInputField.SetTextWithoutNotify(text2);
			}
			return text2;
		}

		private void RefreshConfirmButton(string text)
		{
			if (!m_Confirming)
			{
				m_ConfirmButton.interactable = !string.IsNullOrEmpty(text);
			}
		}

		public void HandleConfirm()
		{
			if (m_Confirming)
			{
				return;
			}
			if (!AreAllTermsAgreed())
			{
				ShowAgreeHintPopup();
				return;
			}
			string playerName = ApplyNameLimit();
			m_Confirming = true;
			m_CharacterNameInputField.interactable = false;
			m_ConfirmButton.interactable = false;
			LockInteractable = true;
			SetInteractable(interactable: false);
			m_ContractAnimator.Play(m_SignAnimation);
			DG.Tweening.Sequence sequence = DOTween.Sequence();
			sequence.AppendInterval(m_ConfirmDelay);
			sequence.AppendCallback(() =>
			{
				Singleton<PPMainApplication>.Instance.GameManager.UpdatePlayerName(playerName);
				LockInteractable = false;
				OnCancel();
				Singleton<PPMainApplication>.Instance.AchievementManager?.NotifyContractSigned();
				m_OnConfirm?.Invoke();
			});
			sequence.InsertCallback(m_CollectEffectDelay, () =>
			{
				PlayNameCollectEffect(playerName);
			});
			sequence.SetLink(gameObject);
			sequence.Play();
		}

		private void PlayNameCollectEffect(string playerName)
		{
			MainHUDPresenter mainHUDPresenter = ((Singleton<PPCoreApplication>.Instance != null) ? Singleton<PPCoreApplication>.Instance.MainHUDPresenter : null);
			if (mainHUDPresenter != null && !string.IsNullOrEmpty(playerName))
			{
				KeywordCollectedEffectDto effectDto = new KeywordCollectedEffectDto
				{
					LocalizedTextProperty = new LocalizedTextProperty(playerName, null),
					TextSettingKey = m_CollectEffectTextSettingKey,
					FontSize = m_CollectEffectFontSize,
					StartPositon = m_CharacterNameInputField.textComponent.transform.position
				};
				mainHUDPresenter.PlayCollectEffectOnly(effectDto);
			}
		}

		private static string LimitNameLength(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(text);
			while (textElementEnumerator.MoveNext())
			{
				string textElement = textElementEnumerator.GetTextElement();
				int num2 = (IsAscii(textElement) ? 1 : 2);
				if (num + num2 > 16)
				{
					break;
				}
				stringBuilder.Append(textElement);
				num += num2;
			}
			return stringBuilder.ToString();
		}

		private static bool IsAscii(string textElement)
		{
			if (string.IsNullOrEmpty(textElement))
			{
				return false;
			}
			return char.ConvertToUtf32(textElement, 0) <= 127;
		}
	}
}
