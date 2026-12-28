using LuXuan.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPResearchLogButton : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField]
		private LocalizeStringEvent m_Label;

		[Tooltip("同物件上的 LToggle（可留空），SetSelected 時會同步其開關狀態")]
		[SerializeField]
		private LToggle m_Toggle;

		[Tooltip("條目 Icon 的顯示 Image（可留空），由 SetIcon 更新")]
		[SerializeField]
		private Image m_IconImage;

		[Tooltip("（可留空）「已完成」狀態改用的轉場器，SetCompleted(true) 時取代 m_Toggle 原本的轉場器；建議複製原本那個 LToggleTransition 再改配色。留空則完成與否外觀相同。")]
		[SerializeField]
		private LToggleTransition m_CompletedToggleTransition;

		private IPPResearchLogButtonDelegate m_Delegate;

		private LToggleTransition m_DefaultToggleTransition;

		private bool m_HasCachedDefaultTransition;

		public int Index { get; private set; }

		public LocalizeStringEvent Label => m_Label;

		public void Setup(int index, LocalizedString label, IPPResearchLogButtonDelegate d)
		{
			Index = index;
			m_Delegate = d;
			if (m_Label != null)
			{
				m_Label.StringReference = label;
				m_Label.RefreshString();
			}
			SetSelected(isSelected: false);
		}

		public void Setup(int index, string plainLabel, IPPResearchLogButtonDelegate d)
		{
			Index = index;
			m_Delegate = d;
			if (m_Label != null)
			{
				m_Label.StringReference = new LocalizedString();
				m_Label.enabled = false;
				TMP_Text componentInChildren = m_Label.GetComponentInChildren<TMP_Text>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.text = plainLabel;
				}
			}
			SetSelected(isSelected: false);
		}

		public void HandleClick()
		{
			m_Delegate?.OnResearchLogButtonClicked(this);
		}

		public void SetIcon(Sprite icon)
		{
			if (!(m_IconImage == null))
			{
				m_IconImage.sprite = icon;
				m_IconImage.gameObject.SetActive(icon != null);
			}
		}

		public void SetInteractable(bool isInteractable)
		{
			if (m_Toggle != null)
			{
				m_Toggle.interactable = isInteractable;
			}
		}

		public void SetCompleted(bool isCompleted)
		{
			if (!(m_Toggle == null) && !(m_CompletedToggleTransition == null))
			{
				if (!m_HasCachedDefaultTransition)
				{
					m_DefaultToggleTransition = m_Toggle.ToggleTransition;
					m_HasCachedDefaultTransition = true;
				}
				m_Toggle.SetToggleTransition(isCompleted ? m_CompletedToggleTransition : m_DefaultToggleTransition);
			}
		}

		public void SetSelected(bool isSelected)
		{
			if (m_Toggle != null)
			{
				m_Toggle.Switch(isSelected, notifyEvent: false, playAudio: false, instantTransition: true);
			}
		}
	}
}
