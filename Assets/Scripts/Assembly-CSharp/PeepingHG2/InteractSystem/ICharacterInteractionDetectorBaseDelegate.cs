using PeepingHG2.Character;
using UnityEngine;

namespace PeepingHG2.InteractSystem
{
	public interface ICharacterInteractionDetectorBaseDelegate
	{
		GameObject PlayerObject { get; }

		CharacterView_Protagonist PlayerView { get; }
	}
}
