using System;
using LuXuan.Character;
using LuXuan.Unity.Timeline;

namespace PeepingHG2.Character
{
	[Serializable]
	public class CharacterAstarPlayableBehavior : LPausablePlayableBehaviour
	{
		public CharacterView_Mono CharacterView;

		public bool UseOriginPositionAsFrom;

		public CharacterAstarTarget From;

		public CharacterAstarTarget To;

		public void SetCharacterView(CharacterView_Mono characterView)
		{
			CharacterView = characterView;
		}
	}
}
