using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionBehaviour_EventTrigger : CharacterInteractionBehaviour
	{
		[SerializeField]
		private UnityEvent<BaseEventData> m_Event;

		public override void HandlePointerClick(PointerEventData eventData)
		{
			HandleInteract();
		}

		public override void HandleInteract()
		{
			m_Event.Invoke(null);
		}
	}
}
