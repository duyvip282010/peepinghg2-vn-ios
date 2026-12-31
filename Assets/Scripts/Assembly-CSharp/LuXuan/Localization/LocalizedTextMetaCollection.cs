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
			return _textSettings.Find((LocalizedTextMeta x) => x.Locale != null && x.Locale.Identifier.CultureInfo == cultureInfo);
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
