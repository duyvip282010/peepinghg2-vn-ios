using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCreditsEntryMeta
	{
		public PPCreditsEntryType Type;

		[Tooltip("英文（標題/職稱/名單用）")]
		public string En;

		[Tooltip("母語（標題/職稱/名單用）")]
		public string Native;

		[Tooltip("Image 列：對應 Images 登記表的 key")]
		public string ImageKey;

		[Tooltip("Spacer 列：間隔高度（px）")]
		public float SpacerHeight;

		[Tooltip("此列在 Google Sheet 上的列號（同步時記錄）。立繪輪播的 TriggerRow 以此對位")]
		public int SheetRow;
	}
}
