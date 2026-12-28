using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPartySetting
	{
		[Tooltip("Party 識別 id。PPNode_PartyMode 以此啟動；劇情表那一列的 trigger_id 也填這個")]
		public string PartyId;

		[Tooltip("磁鐵放在任一格時加上的 condition（劇情表該列的條件欄要填同一個字串）。派對結束時自動移除")]
		public string ConditionId;

		[Tooltip("觸發此場 party 的冰箱磁鐵 ID（PPMagneticView 的 ID）。派對結束時自動歸位；派對磁鐵彼此不能放同一格")]
		public string MagnetId;

		[Tooltip("派對專用場地（Party_ 開頭的 LocationType）。開場切鏡頭、角色搬到場地 prefab 內的 PartyAnchor_{ActorId} 錨點")]
		public PPLocationType LocationType;

		[Tooltip("參與角色（對應 InteractableObjModel 的 id）。場地 prefab 內要有同名錨點 PartyAnchor_{ActorId}")]
		public List<DialogueActorId> ParticipantActorIds = new List<DialogueActorId>();

		[Tooltip("雙人 Idle 彩蛋（選填，ActorA 留空 = 無）。位置用場地 prefab 內的 DuoAnchor_A / DuoAnchor_B")]
		public PPPartyDuoIdleSetting DuoIdle;
	}
}
