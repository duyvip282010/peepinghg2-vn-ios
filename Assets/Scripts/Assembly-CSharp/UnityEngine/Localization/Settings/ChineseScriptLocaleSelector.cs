using System;
using System.Globalization;

namespace UnityEngine.Localization.Settings
{
	[Serializable]
	[DisplayName("Chinese Script Locale Selector", null)]
	public class ChineseScriptLocaleSelector : IStartupLocaleSelector
	{
		private const string SimplifiedChineseCode = "zh-CN";

		private const string TraditionalChineseCode = "zh-TW";

		public Locale GetStartupLocale(ILocalesProvider availableLocales)
		{
			string text = ResolveFromCultureName(CultureInfo.CurrentUICulture.Name) ?? ResolveFromSystemLanguage(Application.systemLanguage);
			if (!string.IsNullOrEmpty(text))
			{
				return availableLocales.GetLocale(text);
			}
			return null;
		}

		public static string ResolveFromCultureName(string cultureName)
		{
			if (string.IsNullOrEmpty(cultureName))
			{
				return null;
			}
			string text = cultureName.ToLowerInvariant();
			if (text != "zh" && !text.StartsWith("zh-", StringComparison.Ordinal))
			{
				return null;
			}
			if (text.Contains("hant") || text.EndsWith("-tw", StringComparison.Ordinal) || text.EndsWith("-hk", StringComparison.Ordinal) || text.EndsWith("-mo", StringComparison.Ordinal))
			{
				return "zh-TW";
			}
			if (text.Contains("hans") || text.EndsWith("-cn", StringComparison.Ordinal) || text.EndsWith("-sg", StringComparison.Ordinal) || text.EndsWith("-my", StringComparison.Ordinal))
			{
				return "zh-CN";
			}
			return null;
		}

		private static string ResolveFromSystemLanguage(SystemLanguage systemLanguage)
		{
			return systemLanguage switch
			{
				SystemLanguage.ChineseSimplified => "zh-CN", 
				SystemLanguage.ChineseTraditional => "zh-TW", 
				_ => null, 
			};
		}
	}
}
