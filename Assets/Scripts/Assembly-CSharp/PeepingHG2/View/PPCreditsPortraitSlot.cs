using System;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public class PPCreditsPortraitSlot
	{
		[Tooltip("立繪掛點。編輯時擺在「顯示位置」，隱藏位置由 HiddenOffset 推算")]
		public RectTransform Container;

		[Tooltip("滑出畫面外的位移（相對顯示位置），例如左側 slot 填 (-800, 0)")]
		public Vector2 HiddenOffset;
	}
}
