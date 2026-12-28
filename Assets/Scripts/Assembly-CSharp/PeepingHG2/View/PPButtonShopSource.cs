using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPButtonShopSource : PPShopSourceBase
	{
		private readonly List<PPButtonShopEntryModel> m_Entries;

		private readonly List<string> m_CurrencyItemIds;

		public PPButtonShopSource(List<PPButtonShopEntryModel> entries, List<string> currencyItemIds)
		{
			m_Entries = entries ?? new List<PPButtonShopEntryModel>();
			m_CurrencyItemIds = currencyItemIds ?? new List<string>();
		}

		public override List<PPItemModel> GetItemList()
		{
			List<PPItemModel> list = new List<PPItemModel>();
			foreach (PPButtonShopEntryModel entry in m_Entries)
			{
				list.Add(entry.Item);
			}
			return list;
		}

		public override List<PPShopCurrencyData> GetCurrencyList()
		{
			List<PPShopCurrencyData> list = new List<PPShopCurrencyData>();
			foreach (string currencyItemId in m_CurrencyItemIds)
			{
				PPItemModel itemModel = GameManager.GetItemModel(currencyItemId);
				list.Add(new PPShopCurrencyData
				{
					Icon = itemModel?.Img,
					Text = GameManager.GetItemNumberInBag(currencyItemId).ToString()
				});
			}
			return list;
		}

		public override bool IsRevealed(string itemId)
		{
			return GameManager.IsButtonShopItemUnlocked(GetEntry(itemId));
		}

		public override bool CanBuy(string itemId)
		{
			return GameManager.CanBuyButtonShopItem(GetEntry(itemId));
		}

		public override bool Buy(string itemId)
		{
			return GameManager.BuyButtonShopItem(GetEntry(itemId));
		}

		public override int GetRemainNumber(string itemId)
		{
			return GetEntry(itemId)?.RemainNumber ?? 0;
		}

		public override string GetCostText(string itemId)
		{
			PPButtonShopEntryModel entry = GetEntry(itemId);
			if (entry == null)
			{
				return string.Empty;
			}
			return $"x{entry.CostNumber}";
		}

		public override Sprite GetCostIcon(string itemId)
		{
			return GetEntry(itemId)?.CostItem.Img;
		}

		public override string GetConditionText(string itemId)
		{
			PPButtonShopEntryModel entry = GetEntry(itemId);
			if (entry == null)
			{
				return null;
			}
			return PPExtension.GetItemLocalizedText("item_condition", "需要職位", new Dictionary<string, string> { 
			{
				"WorkState",
				entry.NeedWorkState.ToLocalizedText()
			} });
		}

		public override bool IsConditionMet(string itemId)
		{
			return GameManager.IsButtonShopItemWorkStateMet(GetEntry(itemId));
		}

		public override string GetStoryIdAfterBuy(string itemId)
		{
			PPButtonShopEntryModel entry = GetEntry(itemId);
			if (entry == null)
			{
				return string.Empty;
			}
			return entry.StoryId;
		}

		public override bool IsBuyBlockedByCondition(string itemId)
		{
			PPButtonShopEntryModel entry = GetEntry(itemId);
			if (entry == null || entry.BuyConditionIds == null || entry.BuyConditionIds.Count == 0)
			{
				return false;
			}
			return !GameManager.IsButtonShopItemBuyConditionMet(entry);
		}

		private PPButtonShopEntryModel GetEntry(string itemId)
		{
			foreach (PPButtonShopEntryModel entry in m_Entries)
			{
				if (entry.ItemId == itemId)
				{
					return entry;
				}
			}
			return null;
		}
	}
}
