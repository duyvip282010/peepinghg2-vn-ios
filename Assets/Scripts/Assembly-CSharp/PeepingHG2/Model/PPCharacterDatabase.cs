using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "PeepingHG2/Character Database")]
	public class PPCharacterDatabase : ScriptableObject
	{
		[Tooltip("A list of all character data assets in the game.")]
		public List<PPCharacterData> Characters;
	}
}
