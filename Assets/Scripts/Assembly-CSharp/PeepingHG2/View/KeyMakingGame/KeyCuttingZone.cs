using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View.KeyMakingGame
{
	public class KeyCuttingZone : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		[SerializeField]
		private int m_SectionIndex;

		[SerializeField]
		private int m_DepthIndex;

		[SerializeField]
		private float m_SnapYOffest;

		private IPPKeyCuttingZoneDelegate m_Delegate;

		public void Init(int sectionIndex, int depthIndex, IPPKeyCuttingZoneDelegate d)
		{
			m_SectionIndex = sectionIndex;
			m_DepthIndex = depthIndex;
			m_Delegate = d;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_Delegate?.OnZoneHoverEnter(m_SectionIndex, m_DepthIndex, transform as RectTransform, m_SnapYOffest);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_Delegate?.OnZoneHoverExit();
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_Delegate?.OnZoneClick(m_SectionIndex, m_DepthIndex);
			}
		}
	}
}
