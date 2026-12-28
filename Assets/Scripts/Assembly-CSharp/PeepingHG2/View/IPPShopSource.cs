using System.Collections.Generic;
using PeepingHG2.Event;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public interface IPPShopSource
	{
		event PPSimpleEvent OnChanged;

		List<PPItemModel> GetItemList();

		List<PPShopCurrencyData> GetCurrencyList();

		bool IsRevealed(string itemId);

		bool CanBuy(string itemId);

		bool Buy(string itemId);

		int GetRemainNumber(string itemId);

		string GetCostText(string itemId);

		Sprite GetCostIcon(string itemId);

		string GetConditionText(string itemId);

		bool IsConditionMet(string itemId);

		bool IsBuyBlockedByCondition(string itemId);

		string GetStoryIdAfterBuy(string itemId);

		void Dispose();
	}
}
