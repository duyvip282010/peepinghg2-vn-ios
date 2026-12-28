using System;
using UnityEngine.Localization;

namespace LuXuan.Localization
{
	[Serializable]
	public struct LocalizedTextMeta
	{
		public Locale Locale;

		public string FontAssetKey;

		public string MaterialAssetKey;

		public float FontSizeRatio;

		public float CharacterSpacingBias;

		public float LineSpacingBias;

		public LocalizedTextMeta(Locale locale, string fontAssetKey, string materialAssetKey, float fontSizeRatio, float characterSpacingBias, float lineSpacingBias)
		{
			Locale = locale;
			FontAssetKey = fontAssetKey;
			MaterialAssetKey = materialAssetKey;
			FontSizeRatio = fontSizeRatio;
			CharacterSpacingBias = characterSpacingBias;
			LineSpacingBias = lineSpacingBias;
		}

		public override readonly string ToString()
		{
			return $"Locale: {Locale}, FontAssetKey: {FontAssetKey}, MaterialAssetKey: {MaterialAssetKey}," + $"FontSizeRatio: {FontSizeRatio}, CharacterSpacingBias: {CharacterSpacingBias}, LineSpacingBias: {LineSpacingBias}";
		}
	}
}
