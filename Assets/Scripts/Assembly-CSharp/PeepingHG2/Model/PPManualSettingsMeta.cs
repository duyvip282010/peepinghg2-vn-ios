using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "manual_settings", menuName = "PeepingHG2/社畜大全手冊/手冊設定")]
	public class PPManualSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public string SheetGid;

		public List<PPManualEntryMeta> ManualEntries;

		public PPManualSettingsMeta()
		{
			ManualEntries = new List<PPManualEntryMeta>();
		}
	}
}
