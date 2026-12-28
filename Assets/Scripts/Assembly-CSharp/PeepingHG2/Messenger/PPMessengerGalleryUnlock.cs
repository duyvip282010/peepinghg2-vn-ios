using System;
using UnityEngine;

namespace PeepingHG2.Messenger
{
	[Serializable]
	public class PPMessengerGalleryUnlock
	{
		[Tooltip("訊息 Key（type＝圖片的那一列，同 MessengerStickers 的 entry key）")]
		public string MessageKey;

		[Tooltip("gallery_stories_meta 登錄表裡的畫廊 ID（照片項目）")]
		public string GalleryId;
	}
}
