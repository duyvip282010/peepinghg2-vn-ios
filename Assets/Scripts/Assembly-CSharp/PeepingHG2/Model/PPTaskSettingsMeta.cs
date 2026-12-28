using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "task_settings", menuName = "PeepingHG2/任務/任務內容設定")]
	public class PPTaskSettingsMeta : ScriptableObject
	{
		[Header("Google Sheet Settings")]
		public string SheetId;

		public string Gid;

		public bool SyncedAsDemo;

		[Header("Task Data")]
		public List<PPTaskMeta> Tasks;
	}
}
