using LuXuan.InteractSystem;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractablePresenter
	{
		public InteractablePresenter(IObjectResolver objectResolver)
		{
			InteractableMono[] array = Object.FindObjectsByType<InteractableMono>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (InteractableMono instance in array)
			{
				objectResolver.Inject(instance);
			}
			CharacterInteractionBehaviour[] array2 = Object.FindObjectsByType<CharacterInteractionBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (CharacterInteractionBehaviour instance2 in array2)
			{
				objectResolver.Inject(instance2);
			}
		}
	}
}
