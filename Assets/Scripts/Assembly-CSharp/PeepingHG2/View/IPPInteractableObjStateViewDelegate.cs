using UnityEngine;

namespace PeepingHG2.View
{
	public interface IPPInteractableObjStateViewDelegate
	{
		bool IsAllowedToInteractWhenUncontrollable { get; }

		void HandleTriggerEnter(Collider2D collision);

		void HandleTriggerExit(Collider2D collision);

		void HandleInteract();

		bool CheckStoryModelnMonitorMode();
	}
}
