using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPGalleryPreviewItemView : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private Image m_ThumbnailImage;

		[SerializeField]
		private Sprite m_LockedThumbnail;

		[SerializeField]
		private GameObject m_LockedOverlay;

		[SerializeField]
		private GameObject m_HoverOverlay;

		[SerializeField]
		private GameObject m_BadgeIcon;

		[SerializeField]
		private GameObject m_PartyIcon;

		[SerializeField]
		private LocalizeStringEvent m_HintStringEvent;

		private int m_Index;

		private IPPGalleryPreviewItemViewDelegate m_Delegate;

		private bool m_IsUnlocked;

		private bool m_IsSelected;

		private bool m_IsHovered;

		public void UpdateView(int index, Sprite thumbnail, bool isUnlocked, bool isNew, bool isPartyInteractive, LocalizedString unlockHint, IPPGalleryPreviewItemViewDelegate d)
		{
			m_Index = index;
			m_IsUnlocked = isUnlocked;
			m_Delegate = d;
			Sprite sprite = ((!isUnlocked && m_LockedThumbnail != null) ? m_LockedThumbnail : thumbnail);
			if (m_ThumbnailImage != null && sprite != null)
			{
				m_ThumbnailImage.sprite = sprite;
			}
			if (m_LockedOverlay != null)
			{
				m_LockedOverlay.SetActive(!isUnlocked);
			}
			if (m_BadgeIcon != null)
			{
				m_BadgeIcon.SetActive(isNew);
			}
			if (m_PartyIcon != null)
			{
				m_PartyIcon.SetActive(isPartyInteractive);
			}
			UpdateHint(isUnlocked ? null : unlockHint);
		}

		private void UpdateHint(LocalizedString unlockHint)
		{
			if (!(m_HintStringEvent == null))
			{
				bool flag = unlockHint != null && !unlockHint.IsEmpty;
				m_HintStringEvent.gameObject.SetActive(flag);
				if (flag)
				{
					m_HintStringEvent.StringReference = unlockHint;
					m_HintStringEvent.RefreshString();
				}
			}
		}

		public void HandleClick()
		{
			if (m_IsUnlocked)
			{
				m_Delegate.OnPreviewItemClicked(m_Index);
			}
		}

		public void SetSelected(bool selected)
		{
			m_IsSelected = selected;
			RefreshHoverOverlay();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_IsHovered = true;
			RefreshHoverOverlay();
			if (m_IsUnlocked)
			{
				m_Delegate?.OnPreviewItemHovered(m_Index);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_IsHovered = false;
			RefreshHoverOverlay();
		}

		private void RefreshHoverOverlay()
		{
			if (m_HoverOverlay != null)
			{
				m_HoverOverlay.SetActive(m_IsHovered || m_IsSelected);
			}
		}
	}
}
