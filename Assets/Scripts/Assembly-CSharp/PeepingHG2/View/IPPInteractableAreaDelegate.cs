using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public interface IPPInteractableAreaDelegate
	{
		bool IsAllowedToInteractWhenUncontrollable { get; }

		void HandlePointerClick(PointerEventData eventData, Vector3? approachPos = null);

		void HandlePointerEnter(PointerEventData eventData);

		void HandlePointerExit(PointerEventData eventData);

		void HandleTriggerEnter(Collider2D collision);

		void HandleTriggerExit(Collider2D collision);

		void HandleInteract();
	}
}
