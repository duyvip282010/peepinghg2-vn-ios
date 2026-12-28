using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationPortraitItem : PPBadgeableViewBase
	{
		[Tooltip("同物件上的 LToggle，選中狀態與點擊事件都走它")]
		[SerializeField]
		private LToggle m_Toggle;

		[SerializeField]
		private Image m_PortraitImage;

		[SerializeField]
		private TextMeshProUGUI m_NameText;

		[SerializeField]
		private Sprite m_FallbackPortrait;

		private IPPMenuView_InvestigationPortraitItemDelegate m_Delegate;

		public string CharacterId { get; private set; }

		public LToggle Toggle => m_Toggle;

		public void UpdateView(string characterId, IPPMenuView_InvestigationPortraitItemDelegate d)
		{
			CharacterId = characterId;
			m_Delegate = d;
			if (m_Toggle != null)
			{
				m_Toggle.SetOnSwitchAction(HandleSwitch);
			}
			PPCharacterSettingManager characterSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
			LocalizedString characterName = characterSettingManager.GetCharacterName(characterId);
			m_NameText.text = Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.FormatLocalizedString(characterName);
			Sprite currentInvestigationPortrait = characterSettingManager.GetCurrentInvestigationPortrait(characterId);
			m_PortraitImage.sprite = ((currentInvestigationPortrait != null) ? currentInvestigationPortrait : m_FallbackPortrait);
		}

		private void HandleSwitch(bool isOn)
		{
			if (isOn)
			{
				m_Delegate?.OnPortraitItemClicked(CharacterId, this);
			}
		}

		public void UpdateSelected(string selectedCharacterId)
		{
			if (m_Toggle == null)
			{
				return;
			}
			bool flag = CharacterId == selectedCharacterId;
			if (m_Toggle.ToggleGroup != null)
			{
				if (flag)
				{
					m_Toggle.ToggleGroup.SwitchToToggle(m_Toggle, ignoreSameToggle: true, notifyEvent: false, playAudio: false, instantTransition: true);
				}
			}
			else
			{
				m_Toggle.Switch(flag, notifyEvent: false, playAudio: false, instantTransition: true);
			}
		}

		private void OnDestroy()
		{
			if (m_Toggle != null)
			{
				m_Toggle.ResetOnSwitchAction();
			}
		}
	}
}
