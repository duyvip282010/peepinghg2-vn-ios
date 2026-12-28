using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPGoldShopSource : PPShopSourceBase
	{
		private readonly List<PPItemModel> m_ItemList;

		public PPGoldShopSource(List<PPItemModel> itemList)
		{
			m_ItemList = itemList ?? new List<PPItemModel>();
			PPGameModel gameModel = GameManager.GameModel;
			gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Combine(gameModel.OnGoldChanged, new PPSimpleEvent(HandleChanged));
		}

		public override void Dispose()
		{
			base.Dispose();
			if (!(Singleton<PPMainApplication>.Instance == null) && Singleton<PPMainApplication>.Instance.GameManager != null)
			{
				PPGameModel gameModel = GameManager.GameModel;
				gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Remove(gameModel.OnGoldChanged, new PPSimpleEvent(HandleChanged));
			}
		}

		public override List<PPItemModel> GetItemList()
		{
			return m_ItemList;
		}

		public override List<PPShopCurrencyData> GetCurrencyList()
		{
			return new List<PPShopCurrencyData>
			{
				new PPShopCurrencyData
				{
					Icon = null,
					Text = $"${GameManager.CurrentGold}"
				}
			};
		}

		public override bool IsRevealed(string itemId)
		{
			PPItemModel itemModel = GameManager.GetItemModel(itemId);
			if (itemModel != null)
			{
				return Singleton<PPMainApplication>.Instance.StoryManager.AreAllConditionsMet(itemModel.ConditionIds);
			}
			return false;
		}

		public override bool CanBuy(string itemId)
		{
			return GameManager.CanBuyItem(itemId);
		}

		public override bool Buy(string itemId)
		{
			return GameManager.BuyItem(itemId);
		}

		public override int GetRemainNumber(string itemId)
		{
			PPItemModel itemModel = GameManager.GetItemModel(itemId);
			if (itemModel == null)
			{
				return 0;
			}
			return itemModel.Number - itemModel.SoldNumber;
		}

		public override string GetCostText(string itemId)
		{
			PPItemModel itemModel = GameManager.GetItemModel(itemId);
			if (itemModel == null)
			{
				return string.Empty;
			}
			return $"${itemModel.Price}";
		}

		public override Sprite GetCostIcon(string itemId)
		{
			return null;
		}

		public override string GetConditionText(string itemId)
		{
			PPItemModel itemModel = GameManager.GetItemModel(itemId);
			if (itemModel == null)
			{
				return null;
			}
			return PPExtension.GetItemLocalizedText("item_condition", "需要職位", new Dictionary<string, string> { 
			{
				"WorkState",
				itemModel.NeedWorkState.ToLocalizedText()
			} });
		}

		public override bool IsConditionMet(string itemId)
		{
			return GameManager.IsItemUnlocked(itemId);
		}

		public override string GetStoryIdAfterBuy(string itemId)
		{
			return string.Empty;
		}

		public override bool IsBuyBlockedByCondition(string itemId)
		{
			return false;
		}
	}
}
