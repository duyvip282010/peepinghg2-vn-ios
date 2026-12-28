using System.Collections.Generic;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMonitorGroupButton : MonoBehaviour
	{
		[SerializeField]
		private List<PPMonitorSelectionButton> m_ChildButtons;

		[SerializeField]
		private List<LocalizeStringEvent> m_DisplayedTexts;

		[SerializeField]
		private LocalizedString m_LocStr_Name;

		[SerializeField]
		private LocalizedString m_LocStr_NotSetUP;

		[SerializeField]
		private LButton m_Button;

		[Header("Displayed Backgound")]
		[SerializeField]
		private Image m_Bgn;

		[SerializeField]
		private Sprite m_BgnSprite_Default;

		[SerializeField]
		private Sprite m_BgnSprite_Active;

		[Header("紅點（任一子台有沒看過的內容）")]
		[Tooltip("各外觀狀態底下的 badge 都要拉進來，一起開關。")]
		[SerializeField]
		private List<GameObject> m_RedDots = new List<GameObject>();

		private IPPMonitorGroupButtonDelegate m_Delegate;

		public List<PPMonitorSelectionButton> ChildButtons => m_ChildButtons;

		public void UpdateRedDot(PPMonitorRedDot redDot)
		{
			bool active = false;
			foreach (PPMonitorSelectionButton childButton in m_ChildButtons)
			{
				if (childButton != null && redDot.HasNew(childButton.MonitorID))
				{
					active = true;
					break;
				}
			}
			foreach (GameObject redDot2 in m_RedDots)
			{
				if (redDot2 != null)
				{
					redDot2.SetActive(active);
				}
			}
		}

		public void Init(IPPMonitorGroupButtonDelegate d)
		{
			m_Delegate = d;
		}

		public void SetButtonActiveState(bool isActive)
		{
			if (m_Bgn != null)
			{
				m_Bgn.sprite = (isActive ? m_BgnSprite_Active : m_BgnSprite_Default);
			}
		}

		public void UpdateGroupState(PPMonitorManager monitorManager)
		{
			bool flag = false;
			foreach (PPMonitorSelectionButton childButton in m_ChildButtons)
			{
				if (monitorManager.GetMonitorSetupState(childButton.MonitorID))
				{
					flag = true;
					break;
				}
			}
			if (m_Button != null)
			{
				m_Button.interactable = flag;
			}
			LocalizedString stringReference = (flag ? m_LocStr_Name : m_LocStr_NotSetUP);
			if (m_DisplayedTexts == null)
			{
				return;
			}
			foreach (LocalizeStringEvent displayedText in m_DisplayedTexts)
			{
				if (displayedText != null)
				{
					displayedText.StringReference = stringReference;
				}
			}
		}

		public void HandleOnButtonClick()
		{
			if (m_Delegate != null)
			{
				m_Delegate.OnPPMonitorGroupButtonClicked(this);
			}
		}
	}
}
