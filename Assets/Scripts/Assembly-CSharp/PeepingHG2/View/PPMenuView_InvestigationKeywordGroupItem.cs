using LuXuan.UI;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationKeywordGroupItem : PPBadgeableViewBase
	{
		[Tooltip("同物件上的 LToggle，選中狀態與點擊事件都走它")]
		[SerializeField]
		private LToggle m_Toggle;

		[SerializeField]
		private TextMeshProUGUI m_KeywordGroupTypeText;

		private IPPMenuView_InvestigationKeywordGroupItemDelegate m_Delegate;

		public string KeywordGroupType { get; private set; }

		public LToggle Toggle => m_Toggle;

		public void UpdateView(string keywordGroupType, IPPMenuView_InvestigationKeywordGroupItemDelegate d)
		{
			UpdateView(keywordGroupType, PPExtension.GetUILocalizedText(keywordGroupType), d);
		}

		public void UpdateView(string keywordGroupType, string displayLabel, IPPMenuView_InvestigationKeywordGroupItemDelegate d)
		{
			KeywordGroupType = keywordGroupType;
			m_Delegate = d;
			m_KeywordGroupTypeText.text = displayLabel;
			if (m_Toggle != null)
			{
				m_Toggle.SetOnSwitchAction(HandleSwitch);
			}
		}

		private void HandleSwitch(bool isOn)
		{
			if (isOn)
			{
				m_Delegate?.OnKeywordGroupItemClicked(KeywordGroupType, this);
			}
		}

		public void UpdateSelected(string selectedKeywordGroupType)
		{
			if (m_Toggle == null)
			{
				return;
			}
			bool flag = KeywordGroupType == selectedKeywordGroupType;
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
