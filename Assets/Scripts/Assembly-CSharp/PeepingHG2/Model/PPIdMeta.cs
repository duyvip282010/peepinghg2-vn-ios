using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "id_meta", menuName = "PeepingHG2/Id 設定")]
	public class PPIdMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		[Header("非角色外可以互動的 id")]
		public List<PPOjbTriggerId> ObjTriggerIds;

		[Header("傳送點 id")]
		public List<PPOjbTriggerId> WaypointTriggerIds;

		public int Count => ObjTriggerIds.Count + WaypointTriggerIds.Count;

		public List<string> GetObjListClone()
		{
			return ObjTriggerIds.Select((PPOjbTriggerId id) => id.Id).ToList();
		}

		public List<string> GetWaypointListClone()
		{
			return WaypointTriggerIds.Select((PPOjbTriggerId id) => id.Id).ToList();
		}

		public List<string> GetListClone()
		{
			return GetObjListClone();
		}
	}
}
