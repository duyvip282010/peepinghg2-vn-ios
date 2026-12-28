using TMPro;
using UnityEngine;

namespace LuXuan.Localization
{
	public class LocalizedTextSetting
	{
		public TMP_FontAsset Font { get; private set; }

		public Material Material { get; private set; }

		public float FontSizeRatio { get; private set; }

		public float CharacterSpacingBias { get; private set; }

		public float LineSpacingBias { get; private set; }

		public LocalizedTextSetting(TMP_FontAsset font, Material material, float fontSizeRatio, float characterSpacingBias, float lineSpacingBias)
		{
			Font = font;
			Material = ((material != null) ? material : font.material);
			FontSizeRatio = ((fontSizeRatio == 0f) ? 1f : fontSizeRatio);
			CharacterSpacingBias = characterSpacingBias;
			LineSpacingBias = lineSpacingBias;
		}
	}
}
