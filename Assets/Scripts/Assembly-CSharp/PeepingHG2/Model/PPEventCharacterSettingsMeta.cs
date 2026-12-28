using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "event_character_settings", menuName = "PeepingHG2/事件人物基本設定")]
	public class PPEventCharacterSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public bool SyncedAsDemo;

		public List<PPEventCharacterSetting> EventCharacterSettings;
	}
}
