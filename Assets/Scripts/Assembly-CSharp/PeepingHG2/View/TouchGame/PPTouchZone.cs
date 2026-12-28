using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View.TouchGame
{
	public class PPTouchZone : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public event Action OnTouchDown;

		public event Action OnTouchUp;

		public event Action OnMouseEnter;

		public event Action OnMouseExit;

		public void OnPointerDown(PointerEventData eventData)
		{
			OnTouchDown?.Invoke();
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			OnTouchUp?.Invoke();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			OnMouseEnter?.Invoke();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			OnMouseExit?.Invoke();
		}
	}
}
