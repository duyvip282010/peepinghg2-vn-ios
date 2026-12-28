using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "default_character_settings", menuName = "PeepingHG2/人物基本設定")]
	public class PPDefaultCharacterSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public List<PPDefaultCharacterSetting> DefaultCharacterSettings;
	}
}
