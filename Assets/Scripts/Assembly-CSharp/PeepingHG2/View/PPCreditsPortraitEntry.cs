using System;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public class PPCreditsPortraitEntry
	{
		[Tooltip("character-portrait-settings 裡的 Actor Id")]
		public string ActorId;

		[Tooltip("觸發列號：Google Sheet 左側的列數字。該列頂端從畫面下緣捲出來時換入這位角色。\n留空（0）＝一開始就在場上")]
		public int TriggerRow;

		[Tooltip("skin 名稱。留空取 meta 的第一套。\n多套 skin 的角色（Rin/Yuki）default skin 是空的，務必指定")]
		public string Skin;

		[Tooltip("主動畫名稱。留空取 meta MainAnimations 的第一個")]
		public string Animation;

		[Tooltip("取景位移")]
		public Vector2 Offset;

		[Tooltip("取景縮放")]
		public float Scale = 1f;

		[Tooltip("出現在哪個 slot（Slots 清單索引，例如 0=左、1=右）")]
		public int SlotIndex;
	}
}
