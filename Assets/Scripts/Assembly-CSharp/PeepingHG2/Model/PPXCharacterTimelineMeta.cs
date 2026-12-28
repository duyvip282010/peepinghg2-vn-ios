using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPXCharacterTimelineMeta
	{
		public DialogueActorId CharacterId;

		public List<PPXPostUnitMeta> Posts;

		public PPXCharacterTimelineMeta(DialogueActorId characterId)
		{
			CharacterId = characterId;
			Posts = new List<PPXPostUnitMeta>();
		}
	}
}
