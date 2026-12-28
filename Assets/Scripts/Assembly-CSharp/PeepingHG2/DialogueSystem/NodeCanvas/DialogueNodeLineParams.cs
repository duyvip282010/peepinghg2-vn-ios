using System;
using LuXuan.Localization;
using UnityEngine.Localization;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Serializable]
	public class DialogueNodeLineParams
	{
		public LocalizedString LocalizedString;

		public DialogueNodeLineParams()
		{
			LocalizedString = null;
		}

		public DialogueNodeLineParams(LocalizedString localizedString)
		{
			LocalizedString = localizedString;
		}

		public LocalizationArguments GetArguments()
		{
			return new LocalizationArguments(LocalizedString.Arguments, LocalizedString);
		}

		public bool IsSameValue(DialogueNodeLineParams other)
		{
			if (other == null)
			{
				return false;
			}
			return LocalizedString == other.LocalizedString;
		}

		public DialogueNodeLineParams Clone()
		{
			return new DialogueNodeLineParams(LocalizedString);
		}
	}
}
