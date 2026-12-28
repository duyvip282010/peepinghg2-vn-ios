using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPBubbleLocaleSpeed
	{
		[Tooltip("語系代碼，要與 Localization 的 Locale Identifier 完全一致（zh-TW／zh-CN／en／ja／ko）。")]
		public string LocaleCode;

		[Tooltip("打字速度倍率。1＝照泡泡 prefab 的 Characters Per Second，2＝兩倍快。")]
		[Min(0.1f)]
		public float Multiplier = 1f;
	}
}
