using LuXuan.Localization;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	public class KeywordCollectedEffectDto
	{
		public LocalizedTextProperty LocalizedTextProperty { get; set; }

		public string TextSettingKey { get; set; }

		public float FontSize { get; set; }

		public bool UseMouseAsStartPosition { get; set; }

		public Vector2 StartPositon { get; set; }

		public Vector2 TargetPostion { get; set; }
	}
}
