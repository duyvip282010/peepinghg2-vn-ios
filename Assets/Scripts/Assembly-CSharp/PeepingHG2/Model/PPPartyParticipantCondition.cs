using System;
using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPartyParticipantCondition
	{
		public DialogueActorId Actor;

		[Tooltip("需要成立的 condition，留空 = 不限制")]
		[PPConditionIdDropdown]
		public string ConditionId;
	}
}
