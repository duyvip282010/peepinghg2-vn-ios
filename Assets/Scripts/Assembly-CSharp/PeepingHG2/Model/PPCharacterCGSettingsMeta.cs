using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "character_cg_settings", menuName = "PeepingHG2/Character CG Settings")]
	public class PPCharacterCGSettingsMeta : ScriptableObject
	{
		public List<PPCharacterCGSetting> CharacterCGSettings;
	}
}
