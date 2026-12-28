using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPartyGalleryUnlock
	{
		public DialogueActorId Actor;

		[Tooltip("gallery_stories_meta 登錄表裡的畫廊 ID（Party 動圖項目）")]
		public string GalleryId;

		[Tooltip("同時一起解鎖的其他畫廊 ID（任何類型皆可，例如派對 Idle 動圖）")]
		public List<string> ExtraGalleryIds = new List<string>();
	}
}
