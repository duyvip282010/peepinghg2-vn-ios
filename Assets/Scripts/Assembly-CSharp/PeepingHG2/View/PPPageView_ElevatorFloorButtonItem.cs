using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPageView_ElevatorFloorButtonItem : MonoBehaviour
	{
		[SerializeField]
		private PPLocationType m_LocationType;

		[SerializeField]
		private PPTriggerId m_TriggerId;

		[SerializeField]
		private Image m_ButtonImage;

		[Space]
		[SerializeField]
		private Sprite m_NormalSprite;

		[SerializeField]
		private Sprite m_SelectedSprite;

		[SerializeField]
		private Sprite m_PressedSprite;

		private bool m_IsSelected;

		private IPPPageView_ElevatorFloorButtonItemDelegate m_Delegate;

		public void Init(IPPPageView_ElevatorFloorButtonItemDelegate d)
		{
			m_Delegate = d;
		}

		public void HandleClick()
		{
			m_Delegate?.OnFloorButtonClick(m_LocationType, m_TriggerId);
		}

		public void HandleSelected(PPLocationType selectedLocationType)
		{
			m_IsSelected = selectedLocationType == m_LocationType;
			m_ButtonImage.sprite = (m_IsSelected ? m_SelectedSprite : m_NormalSprite);
		}

		public void HandlePressed()
		{
			m_ButtonImage.sprite = m_PressedSprite;
		}

		public void HandleNormal()
		{
			m_ButtonImage.sprite = (m_IsSelected ? m_SelectedSprite : m_NormalSprite);
		}
	}
}
