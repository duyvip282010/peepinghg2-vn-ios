using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View.KeyMakingGame
{
	public class KeyToolHome : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		[SerializeField]
		private KeyMakingToolType m_ToolType;

		[SerializeField]
		private Animator m_Animator;

		private IPPKeyToolHomeDelegate m_Delegate;

		public KeyMakingToolType ToolType => m_ToolType;

		public void Init(IPPKeyToolHomeDelegate d)
		{
			m_Delegate = d;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_Delegate?.OnHomeHoverEnter(this);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_Delegate?.OnHomeHoverExit(this);
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_Delegate?.OnHomeClick(this);
			}
		}

		public void SetHighlight(bool isHighlight)
		{
			if (m_Animator != null)
			{
				m_Animator.SetBool("Highlight", isHighlight);
			}
		}
	}
}
