using System;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueTimelineActorPortraitParams
	{
		public DialogueActorId Actor;

		[SerializeReference]
		public DialogueTimelinePortraitParams Portrait;

		public DialogueTimelineActorPortraitParams()
		{
			Actor = new DialogueActorId();
			Portrait = new DialogueTimelinePortraitParams();
		}

		public DialogueTimelineActorPortraitParams(DialogueActorId actor, DialogueTimelinePortraitParams portrait)
		{
			Actor = actor;
			Portrait = portrait;
		}
	}
}
