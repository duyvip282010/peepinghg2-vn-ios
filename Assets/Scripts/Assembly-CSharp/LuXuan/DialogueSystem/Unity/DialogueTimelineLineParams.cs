using System;
using LuXuan.Localization;
using UnityEngine.Localization;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueTimelineLineParams
	{
		public LocalizedString LocalizedString;

		public DialogueTimelineLineParams()
		{
			LocalizedString = null;
		}

		public DialogueTimelineLineParams(LocalizedString localizedString)
		{
			LocalizedString = localizedString;
		}

		public LocalizationArguments GetArguments()
		{
			return new LocalizationArguments(LocalizedString.Arguments, LocalizedString);
		}
	}
}
