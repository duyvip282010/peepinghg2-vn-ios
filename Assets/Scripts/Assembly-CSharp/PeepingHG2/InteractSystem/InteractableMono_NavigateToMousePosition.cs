using LuXuan.Character;
using LuXuan.InteractSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_NavigateToMousePosition : InteractableMono
	{
		public override void OnStartInteract(IInteractor interactor)
		{
			if (interactor is IPathfinder pathfinder)
			{
				Vector2 vector = UnityEngine.Camera.main.ScreenToWorldPoint(PPPointerUtil.GetPointerScreenPosition());
				pathfinder.SearchPath(vector);
			}
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
