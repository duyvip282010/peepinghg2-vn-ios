using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "credits_meta", menuName = "PeepingHG2/製作名單")]
	public class PPCreditsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		[Tooltip("名單內容。由 Google Sheet 同步產生，不要手動編輯（會被下次同步蓋掉）")]
		public List<PPCreditsEntryMeta> Entries;

		[Tooltip("圖片登記表。Sheet 的「插入圖片」列以 key 引用這裡的 Sprite")]
		public List<PPCreditsImageMeta> Images;

		public bool TryGetImage(string key, out PPCreditsImageMeta image)
		{
			image = null;
			if (string.IsNullOrEmpty(key) || Images == null)
			{
				return false;
			}
			foreach (PPCreditsImageMeta image2 in Images)
			{
				if (image2 != null && image2.Key == key)
				{
					image = image2;
					return true;
				}
			}
			return false;
		}
	}
}
