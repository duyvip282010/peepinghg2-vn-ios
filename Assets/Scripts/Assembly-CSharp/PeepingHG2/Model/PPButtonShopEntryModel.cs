using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPButtonShopEntryModel
	{
		public PPItemModel Item { get; private set; }

		public PPItemModel CostItem { get; private set; }

		public int CostNumber { get; private set; }

		public PPWorkState NeedWorkState { get; private set; }

		public int Number { get; private set; }

		public List<string> ConditionIds { get; private set; }

		public List<string> BuyConditionIds { get; private set; }

		public string StoryId { get; private set; }

		public int Sort { get; private set; }

		public string ItemId => Item.ItemId;

		public string CostItemId => CostItem.ItemId;

		public int SoldNumber => Item.SoldNumber;

		public bool IsSoldOut => Number <= Item.SoldNumber;

		public int RemainNumber => Number - Item.SoldNumber;

		public static PPButtonShopEntryModel Create(PPButtonShopEntryMeta meta, PPItemModel item, PPItemModel costItem)
		{
			return new PPButtonShopEntryModel(meta, item, costItem);
		}

		private PPButtonShopEntryModel(PPButtonShopEntryMeta meta, PPItemModel item, PPItemModel costItem)
		{
			Item = item;
			CostItem = costItem;
			CostNumber = meta.CostNumber;
			NeedWorkState = meta.NeedWorkState;
			Number = meta.Number;
			ConditionIds = meta.ConditionIds;
			BuyConditionIds = meta.BuyConditionIds;
			StoryId = meta.StoryId;
			Sort = meta.Sort;
		}
	}
}
