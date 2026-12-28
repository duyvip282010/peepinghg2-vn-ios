using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "work_state_map_event_meta", menuName = "PeepingHG2/工作狀態/工作狀態對應事件設定")]
	public class PPWorkStateMapEventMeta : ScriptableObject
	{
		public List<PPWorkStateMapEvent> WorkStateMapEvents;
	}
}
