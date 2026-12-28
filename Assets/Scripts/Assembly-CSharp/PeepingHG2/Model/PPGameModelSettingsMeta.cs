using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "GameModelSettings", menuName = "PeepingHG2/遊戲 Model 設定")]
	public class PPGameModelSettingsMeta : ScriptableObject
	{
		[Header("Google Sheet Settings - Work State Performance")]
		public string WorkStateSheetId;

		public string WorkStateGid;

		public bool SyncedAsDemo;

		[Header("Game Model Data")]
		public List<PPWorkStateLevelRawData> WorkStateLevels;
	}
}
