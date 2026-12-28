using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "hint_settings_meta", menuName = "PeepingHG2/提示設定")]
	public class PPHintSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public List<PPHintSetting> HintSettings;

		public List<PPUnderwearWangDesc> UnderwearWangDescs;
	}
}
