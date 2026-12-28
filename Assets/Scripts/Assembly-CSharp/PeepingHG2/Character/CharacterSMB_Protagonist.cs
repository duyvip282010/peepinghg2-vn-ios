using LuXuan.Character;
using UnityEngine;

namespace PeepingHG2.Character
{
	public class CharacterSMB_Protagonist : CharacterSMB<CharacterStateID_Protagonist>
	{
		[SerializeField]
		private CharacterStateID_Protagonist _state;

		protected override CharacterStateID_Protagonist GetCharacterState()
		{
			return _state;
		}
	}
}
