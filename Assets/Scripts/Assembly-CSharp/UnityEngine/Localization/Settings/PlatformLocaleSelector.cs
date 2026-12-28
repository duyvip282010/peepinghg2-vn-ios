using System;
using PeepingHG2.Steam;

namespace UnityEngine.Localization.Settings
{
	[Serializable]
	[DisplayName("Platform Locale Selector", null)]
	public class PlatformLocaleSelector : IStartupLocaleSelector
	{
		public Locale GetStartupLocale(ILocalesProvider availableLocales)
		{
			string currentGameLanguage = SteamManager.GetCurrentGameLanguage();
			if (!string.IsNullOrEmpty(currentGameLanguage))
			{
				return availableLocales.GetLocale(currentGameLanguage);
			}
			return null;
		}
	}
}
