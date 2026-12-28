using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionBehaviour : MonoBehaviour, ICharacterInteractionBehaviour
	{
		protected ICharacterInteractionDetectorBaseDelegate _delegate;

		public virtual void Init(ICharacterInteractionDetectorBaseDelegate d)
		{
			_delegate = d;
		}

		public virtual void HandlePointerClick(PointerEventData eventData)
		{
		}

		public virtual void HandlePointerEnter(PointerEventData eventData)
		{
		}

		public virtual void HandlePointerExit(PointerEventData eventData)
		{
		}

		public virtual void HandleTriggerEnter(Collider collision)
		{
		}

		public virtual void HandleTriggerExit(Collider collision)
		{
		}

		public virtual void HandleInteract()
		{
		}
	}
}
