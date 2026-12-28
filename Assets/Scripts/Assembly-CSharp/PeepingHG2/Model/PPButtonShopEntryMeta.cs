using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPButtonShopEntryMeta
	{
		[Tooltip("販售的商品 item id，需存在於 items_meta")]
		public string ItemId;

		[Tooltip("售價的按鈕 item id，例如 item_Button1")]
		public string CostItemId;

		[Tooltip("需要幾顆按鈕")]
		public int CostNumber;

		[Tooltip("需要的職位，不夠時不能購買")]
		public PPWorkState NeedWorkState;

		[Tooltip("庫存，可以買幾次")]
		public int Number;

		[Tooltip("揭露條件，未達成時商品名稱與描述會顯示為 ？？？（不擋購買）")]
		public List<string> ConditionIds;

		[Tooltip("購買條件，未達成時商品看得到但不能買")]
		public List<string> BuyConditionIds;

		[Tooltip("（選填）購買完必定播放的對話 id，留空則不播")]
		public string StoryId;

		[Tooltip("顯示順序，數字小的排前面")]
		public int Sort;

		public PPButtonShopEntryMeta(PPButtonShopEntryRawData rawData, PPWorkState needWorkState)
		{
			ItemId = rawData.item_id;
			CostItemId = rawData.cost_item_id;
			CostNumber = rawData.cost_number;
			NeedWorkState = needWorkState;
			Number = rawData.number;
			ConditionIds = rawData.condition_ids.ToTrimmedList();
			BuyConditionIds = rawData.buy_condition_ids.ToTrimmedList();
			StoryId = rawData.story_id;
			Sort = rawData.sort;
		}
	}
}
