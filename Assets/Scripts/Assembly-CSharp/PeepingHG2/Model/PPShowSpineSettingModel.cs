using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPShowSpineSettingModel
	{
		public DialogueActorId Actor;

		public string Variant = "";

		public string Animation;

		public bool IsLoop = true;

		public string Skin;

		public List<PPAnimationTrack> AdditionalAnimations = new List<PPAnimationTrack>();

		public static PPShowSpineSettingModel Create(string actorId)
		{
			return new PPShowSpineSettingModel(new DialogueActorId(actorId), "", "");
		}

		public PPShowSpineSettingModel()
		{
		}

		private PPShowSpineSettingModel(DialogueActorId actor, string animation, string skin)
		{
			Actor = actor;
			Animation = animation;
			Skin = skin;
		}
	}
}
