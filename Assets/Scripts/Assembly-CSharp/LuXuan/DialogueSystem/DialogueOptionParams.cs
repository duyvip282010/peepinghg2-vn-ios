using System.Collections.Generic;

namespace LuXuan.DialogueSystem
{
	public readonly struct DialogueOptionParams
	{
		public readonly Dictionary<DialogueStringParams, int> Options;

		public readonly float AvailableTime;

		public DialogueOptionParams(Dictionary<DialogueStringParams, int> options, float availableTime)
		{
			Options = options;
			AvailableTime = availableTime;
		}
	}
}
