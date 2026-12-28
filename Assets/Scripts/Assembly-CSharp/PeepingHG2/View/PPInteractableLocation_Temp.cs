using System.Collections.Generic;
using PeepingHG2.Character;

namespace PeepingHG2.View
{
	public class PPInteractableLocation_Temp : PPInteractableLocation
	{
		public override void Init(CharacterView_Protagonist playerView)
		{
			PPInteractableObjViewBase[] componentsInChildren = GetComponentsInChildren<PPInteractableObjViewBase>();
			InteractableObjects = new List<PPInteractableObjViewBase>();
			PPInteractableObjViewBase[] array = componentsInChildren;
			foreach (PPInteractableObjViewBase item in array)
			{
				InteractableObjects.Add(item);
			}
		}
	}
}
