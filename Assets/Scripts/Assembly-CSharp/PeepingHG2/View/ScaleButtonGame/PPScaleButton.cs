using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View.ScaleButtonGame
{
	public class PPScaleButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[SerializeField]
		public int ButtonIndex;

		[SerializeField]
		private GameObject m_HighlightObj;

		[SerializeField]
		private Animator m_VFXAnimator;

		[SerializeField]
		private string m_VFXTriggerName = "Press";

		private IPPScaleButtonDelegate m_Delegate;

		private bool m_IsPressed;

		public void Init(IPPScaleButtonDelegate d)
		{
			m_Delegate = d;
		}

		public void SetHighlight(bool on)
		{
			if (m_HighlightObj != null)
			{
				m_HighlightObj.SetActive(on);
			}
		}

		public void SetInteractable(bool interactable)
		{
			enabled = interactable;
			if (!interactable)
			{
				if (m_IsPressed)
				{
					m_IsPressed = false;
					m_Delegate?.OnButtonReleased(this);
				}
				SetHighlight(on: false);
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_IsPressed = true;
				if (m_VFXAnimator != null)
				{
					m_VFXAnimator.SetTrigger(m_VFXTriggerName);
				}
				m_Delegate?.OnButtonPressed(this);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (m_IsPressed && eventData.button == PointerEventData.InputButton.Left)
			{
				m_IsPressed = false;
				m_Delegate?.OnButtonReleased(this);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_Delegate?.OnButtonHoverEnter(this);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (m_IsPressed)
			{
				m_IsPressed = false;
				m_Delegate?.OnButtonReleased(this);
			}
			m_Delegate?.OnButtonHoverExit(this);
		}

		private void OnDisable()
		{
			if (m_IsPressed)
			{
				m_IsPressed = false;
				m_Delegate?.OnButtonReleased(this);
			}
		}
	}
}
