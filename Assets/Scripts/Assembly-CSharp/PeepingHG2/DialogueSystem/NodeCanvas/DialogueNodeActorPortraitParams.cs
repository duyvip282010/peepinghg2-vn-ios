using System;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Serializable]
	public class DialogueNodeActorPortraitParams
	{
		public DialogueActorId Actor;

		public DialogueNodePortraitParams Portrait;

		public static DialogueNodeActorPortraitParams CreateDefaultFullBodyByActor(string actorId)
		{
			DialogueNodeActorPortraitParams dialogueNodeActorPortraitParams = new DialogueNodeActorPortraitParams();
			dialogueNodeActorPortraitParams.Actor = new DialogueActorId(actorId);
			dialogueNodeActorPortraitParams.Portrait = new DialogueNodePortraitParams
			{
				Id = new DialoguePortraitId("Default"),
				DisplayType = new DialoguePortraitDisplayType("FullBody"),
				SkinId = new DialoguePortraitSkinId(),
				EmotionIds = new DialoguePortraitEmotionId[0]
			};
			return dialogueNodeActorPortraitParams;
		}

		public DialogueNodeActorPortraitParams()
		{
			Actor = new DialogueActorId();
			Portrait = new DialogueNodePortraitParams();
		}

		public DialogueNodeActorPortraitParams(DialogueActorId actor, DialogueNodePortraitParams portrait)
		{
			Actor = actor;
			Portrait = portrait;
		}

		public bool IsSameValue(DialogueNodeActorPortraitParams other)
		{
			if (other == null)
			{
				return false;
			}
			if (Actor != other.Actor)
			{
				return false;
			}
			if (!Portrait.IsSameValue(other.Portrait))
			{
				return false;
			}
			return true;
		}

		public DialogueNodeActorPortraitParams Clone()
		{
			return new DialogueNodeActorPortraitParams(Actor, Portrait);
		}
	}
}
