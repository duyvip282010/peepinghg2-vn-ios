using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCharacterCGSetting
	{
		public DialogueActorId Actor;

		public List<PPCGSetting> CGSettings;
	}
}
