using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace LuXuan.Localization
{
	[CreateAssetMenu(fileName = "LocalizedTextMetaCollection", menuName = "LuXuan/Localization/LocalizedTextMetaCollection", order = 0)]
	public class LocalizedTextMetaCollection : ScriptableObject
	{
		[SerializeField]
		private List<LocalizedTextMeta> _textSettings = new List<LocalizedTextMeta>();

		[field: SerializeField]
		public string Key { get; private set; } = string.Empty;

		public LocalizedTextMeta FindTextSetting(CultureInfo cultureInfo)
		{
			if (_textSettings == null || _textSettings.Count == 0)
			{
				return default;
			}
			if (cultureInfo != null)
			{
				var exact = _textSettings.Find((LocalizedTextMeta x) => x.Locale != null && x.Locale.Identifier.CultureInfo == cultureInfo);
				if (!exact.Equals(default(LocalizedTextMeta))) return exact;
				var lang = cultureInfo.TwoLetterISOLanguageName;
				var byLang = _textSettings.Find((LocalizedTextMeta x) => x.Locale != null && x.Locale.Identifier.CultureInfo != null && x.Locale.Identifier.CultureInfo.TwoLetterISOLanguageName == lang);
				if (!byLang.Equals(default(LocalizedTextMeta))) return byLang;
			}
			var en = _textSettings.Find((LocalizedTextMeta x) => x.Locale != null && x.Locale.Identifier.Code == "en");
			if (!en.Equals(default(LocalizedTextMeta))) return en;
			return _textSettings[0];
		}

		public override string ToString()
		{
			string text = string.Empty;
			foreach (LocalizedTextMeta textSetting in _textSettings)
			{
				text = text + textSetting.ToString() + "\n";
			}
			return "Key: " + Key + "\nTextSettings:\n" + text;
		}
	}
}
