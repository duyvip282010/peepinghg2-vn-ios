using System;
using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPLocationAccessControlMeta
	{
		public DialogueActorId ActorId;

		public PPLocationType LocationType;

		public string ConditionId;

		public string CardId;

		public string EmployeeId;

		public bool IsGrantedByDefault;

		[Tooltip("這張卡的權限下拉選單觸發劇情用的 trigger_id，留空不觸發")]
		public PPAccessControlTriggerIds TriggerIds = new PPAccessControlTriggerIds();
	}
}
