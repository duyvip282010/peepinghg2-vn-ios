using System.Collections.Generic;
using LuXuan.Localization;
using UnityEngine.Localization;

namespace LuXuan.DialogueSystem
{
	public class DialogueTextFormatter : IDialogueTextFormatter
	{
		private readonly ILocalizationService _localizationService;

		private readonly List<object> _genericFormatArgs = new List<object>();

		private readonly Dictionary<string, string> m_ArgumentDic = new Dictionary<string, string>();

		public Dictionary<string, string> ArgumentDic => m_ArgumentDic;

		public DialogueTextFormatter(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		public DialogueString Format(DialogueStringParams sParams)
		{
			sParams.TextFormatArgs.AddArguments(m_ArgumentDic);
			return new DialogueString(new LocalizedTextProperty
			{
				Text = _localizationService.GetLocalizedString(sParams.LocalizedText, sParams.TextFormatArgs)
			}, sParams.IsDisabled);
		}

		public void AddArguments(params object[] args)
		{
			_genericFormatArgs.Add(args);
		}

		public void AddArgumentsToDic(string key, string value)
		{
			if (m_ArgumentDic.ContainsKey(key))
			{
				m_ArgumentDic[key] = value;
			}
			else
			{
				m_ArgumentDic.Add(key, value);
			}
		}

		public void RemoveArguments(params object[] args)
		{
			foreach (object item in args)
			{
				_genericFormatArgs.Remove(item);
			}
		}

		public void ClearArguments()
		{
			_genericFormatArgs.Clear();
		}

		public bool TryGetArgument(string key, out string value)
		{
			foreach (KeyValuePair<string, string> item in m_ArgumentDic)
			{
				_ = item;
			}
			return m_ArgumentDic.TryGetValue(key, out value);
		}

		public string FormatLocalizedString(LocalizedString localizedString)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(m_ArgumentDic);
			if (localizedString.Arguments != null)
			{
				foreach (object argument in localizedString.Arguments)
				{
					if (!(argument is IDictionary<string, string> dictionary2))
					{
						continue;
					}
					foreach (KeyValuePair<string, string> item in dictionary2)
					{
						if (!dictionary.ContainsKey(item.Key))
						{
							dictionary.Add(item.Key, item.Value);
						}
					}
				}
			}
			localizedString.Arguments = new object[1] { dictionary };
			return localizedString.GetLocalizedString();
		}
	}
}
