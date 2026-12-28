using System;
using System.Globalization;

namespace LuXuan.Localization
{
	public interface ILocalizationService : IDisposable
	{
		CultureInfo CurrentCultureInfo { get; }

		event Action<CultureInfo> OnLocaleChanged;

		string GetLocalizedString(LocalizationKey key, LocalizationArguments arguments = null);

		LocalizedTextSetting GetLocalizedTextSetting(string key);

		LocalizedTextProperty GetLocalizedTextProperty(LocalizationKey key, string textSettingKey, LocalizationArguments stringArguments = null);
	}
}
