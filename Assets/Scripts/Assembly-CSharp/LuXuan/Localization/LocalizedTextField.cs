using System;
using UnityEngine;
using UnityEngine.Localization;

namespace LuXuan.Localization
{
	[Serializable]
	public class LocalizedTextField
	{
		[field: SerializeField]
		public LocalizedString LocalizedString { get; set; }

		[field: SerializeField]
		public string TextSettingKey { get; set; }

		public bool IsEmpty
		{
			get
			{
				if (LocalizedString == null || LocalizedString.IsEmpty)
				{
					return string.IsNullOrEmpty(TextSettingKey);
				}
				return false;
			}
		}

		public LocalizedTextField()
		{
			LocalizedString = null;
			TextSettingKey = string.Empty;
		}

		public LocalizedTextField(LocalizedString localizedString, string textSettingKey)
		{
			LocalizedString = localizedString;
			TextSettingKey = textSettingKey;
		}

		public static bool IsNullOrEmpty(LocalizedTextField field)
		{
			return field?.IsEmpty ?? true;
		}

		public string GetLocalizedString()
		{
			return LocalizedString.GetLocalizedString();
		}

		public LocalizationKey GetLocalizationKey()
		{
			return new LocalizationKey((Guid)LocalizedString.TableReference, (long)LocalizedString.TableEntryReference);
		}

		public LocalizationArguments GetArguments()
		{
			return new LocalizationArguments(LocalizedString.Arguments, LocalizedString);
		}
	}
}
