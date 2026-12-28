using System.Collections.Generic;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMonitorSelectionButton : MonoBehaviour, ISelectHandler, IEventSystemHandler
	{
		public string MonitorID;

		[SerializeField]
		private bool m_IsStandalone;

		[Header("Displayed Text")]
		[SerializeField]
		private List<LocalizeStringEvent> m_DisplayedTexts;

		[SerializeField]
		private LocalizedString m_locStr_Name;

		[SerializeField]
		private LocalizedString m_locStr_NotSetUP;

		[Header("Displayed Backgound")]
		[SerializeField]
		private Image m_Bgn;

		[SerializeField]
		private Sprite m_BgnSprite_Default;

		[SerializeField]
		private Sprite m_BgnSprite_Active;

		[Header("Button Component")]
		[SerializeField]
		private LButton m_Button;

		[SerializeField]
		private GameObject m_Miniature;

		[Header("紅點（這台有沒看過的內容）")]
		[Tooltip("各外觀狀態（Normal/HighLighted/Pressed）底下的 badge 都要拉進來，一起開關。")]
		[SerializeField]
		private List<GameObject> m_RedDots = new List<GameObject>();

		private IPPMonitorSelectionButtonDelegate m_Delegate;

		public GameObject Miniature
		{
			get
			{
				if (!(m_Miniature != null))
				{
					return gameObject;
				}
				return m_Miniature;
			}
		}

		public bool IsStandalone => m_IsStandalone;

		public void Init(IPPMonitorSelectionButtonDelegate d)
		{
			m_Delegate = d;
		}

		public void OnSelect(BaseEventData eventData)
		{
			if ((!(m_Button != null) || m_Button.interactable) && (Mouse.current == null || !Mouse.current.leftButton.isPressed) && (Mouse.current == null || !(Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f)))
			{
				HandleOnButtonClick();
			}
		}

		public void HandleOnButtonClick()
		{
			if (m_Delegate != null)
			{
				m_Delegate.OnPPMonitorSelectionButtonClicked(this);
			}
		}

		public void UpdateButtonState(bool hasSetUP)
		{
			if (m_Button != null)
			{
				m_Button.interactable = hasSetUP;
			}
			LocalizedString stringReference = (hasSetUP ? m_locStr_Name : m_locStr_NotSetUP);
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

		public void SetRedDot(bool isOn)
		{
			foreach (GameObject redDot in m_RedDots)
			{
				if (redDot != null)
				{
					redDot.SetActive(isOn);
				}
			}
		}

		public void SetButtonActiveState(bool isActive)
		{
			if (m_Bgn != null)
			{
				m_Bgn.sprite = (isActive ? m_BgnSprite_Active : m_BgnSprite_Default);
			}
		}
	}
}
