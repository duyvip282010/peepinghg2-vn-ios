using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "progress_snapshots", menuName = "PeepingHG2/進度標籤 (Progress Snapshots)")]
	public class PPProgressSnapshotCollection : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			[Tooltip("遊戲內修改器按鈕上顯示的字")]
			public string Label = "新標籤";

			[Tooltip("擷取下來的存檔 JSON（與 persistentDataPath 的 game_N.json 同格式）。空＝尚未擷取，遊戲內按鈕會鎖住")]
			public TextAsset Json;

			[Tooltip("擷取時間與來源，只給人看")]
			public string CapturedInfo;

			public bool HasSnapshot
			{
				get
				{
					if (Json != null)
					{
						return !string.IsNullOrEmpty(Json.text);
					}
					return false;
				}
			}
		}

		[Tooltip("順序＝遊戲內按鈕順序")]
		public List<Entry> Entries = new List<Entry>();
	}
}
