using System;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	public class TMP_LinkFlowSettings
	{
		public static readonly Color32 LegacyDefaultIdleColor = new Color32(94, 199, byte.MaxValue, byte.MaxValue);

		public static readonly TMP_LinkFlowSettings Fallback = new TMP_LinkFlowSettings();

		[Tooltip("還沒蒐集的關鍵字的底色。只會取代 prefab 上仍是舊預設藍（#5EC7FF）的元件；氣泡、植物頁、凜淋浴選單等 prefab 上自訂過顏色的維持原樣，除非勾下面的「強制套用」。")]
		public Color32 IdleColor = new Color32(36, 132, 230, byte.MaxValue);

		[Tooltip("勾選＝上面的底色也蓋掉 prefab 上自訂過的顏色（例如白底氣泡的深藍）。")]
		public bool OverrideCustomIdleColor;

		[Tooltip("流光總開關。關閉＝只用底色、不掃光也不呼吸。個別 prefab 可用 Flow Effect Mode 強制開／關。")]
		public bool EnableFlow = true;

		[Tooltip("亮帶最亮處的顏色，從底色往這個顏色柔和漸變。")]
		public Color32 HighlightColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		[Tooltip("亮帶寬度（字級單位，1＝約一個字寬）。")]
		[Min(0.1f)]
		public float BandWidth = 3f;

		[Tooltip("相鄰兩道亮帶的間距（字級單位）。越小越常掃過。")]
		[Min(0.5f)]
		public float BandSpacing = 12f;

		[Tooltip("亮帶移動速度（每秒幾個字寬），負值＝往左掃。")]
		public float Speed = 9f;

		[Tooltip("亮帶傾斜程度，0＝垂直。")]
		public float Slant = 0.35f;

		[Tooltip("亮帶中心往高光色混的比例，1＝中心完全變成高光色。")]
		[Range(0f, 1f)]
		public float BandStrength = 0.9f;

		[Tooltip("整段關鍵字一起呼吸（變亮）的強度，0＝不呼吸。")]
		[Range(0f, 1f)]
		public float PulseStrength = 0.3f;

		[Tooltip("呼吸頻率（每秒幾次）。")]
		[Min(0f)]
		public float PulseFrequency = 1.2f;

		public Color32 ResolveIdleColor(Color32 prefabIdleColor)
		{
			if (OverrideCustomIdleColor)
			{
				return IdleColor;
			}
			Color32 legacyDefaultIdleColor = LegacyDefaultIdleColor;
			if (prefabIdleColor.r != legacyDefaultIdleColor.r || prefabIdleColor.g != legacyDefaultIdleColor.g || prefabIdleColor.b != legacyDefaultIdleColor.b || prefabIdleColor.a != legacyDefaultIdleColor.a)
			{
				return prefabIdleColor;
			}
			return IdleColor;
		}
	}
}
