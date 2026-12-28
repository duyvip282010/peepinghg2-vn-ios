using System.Collections.Generic;
using UnityEngine.Localization;

namespace LuXuan.DialogueSystem
{
	public interface IDialogueTextFormatter
	{
		Dictionary<string, string> ArgumentDic { get; }

		DialogueString Format(DialogueStringParams sParams);

		void AddArguments(params object[] args);

		void AddArgumentsToDic(string key, string value);

		void RemoveArguments(params object[] args);

		void ClearArguments();

		bool TryGetArgument(string key, out string value);

		string FormatLocalizedString(LocalizedString localizedString);
	}
}
