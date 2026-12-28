using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.InteractSystem
{
	public interface ICharacterInteractionBehaviour
	{
		void Init(ICharacterInteractionDetectorBaseDelegate d);

		void HandlePointerClick(PointerEventData eventData);

		void HandlePointerEnter(PointerEventData eventData);

		void HandlePointerExit(PointerEventData eventData);

		void HandleTriggerEnter(Collider collision);

		void HandleTriggerExit(Collider collision);

		void HandleInteract();
	}
}
