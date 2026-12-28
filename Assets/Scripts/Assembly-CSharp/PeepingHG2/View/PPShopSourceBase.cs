using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public abstract class PPShopSourceBase : IPPShopSource
	{
		protected PPGameManager GameManager => Singleton<PPMainApplication>.Instance.GameManager;

		public event PPSimpleEvent OnChanged;

		protected PPShopSourceBase()
		{
			PPGameManager gameManager = GameManager;
			gameManager.OnItemListUpdated += HandleChanged;
			gameManager.OnBagItemListUpdated += HandleChanged;
		}

		public virtual void Dispose()
		{
			if (!(Singleton<PPMainApplication>.Instance == null) && Singleton<PPMainApplication>.Instance.GameManager != null)
			{
				PPGameManager gameManager = GameManager;
				gameManager.OnItemListUpdated -= HandleChanged;
				gameManager.OnBagItemListUpdated -= HandleChanged;
			}
		}

		protected void HandleChanged()
		{
			OnChanged?.Invoke();
		}

		public abstract List<PPItemModel> GetItemList();

		public abstract List<PPShopCurrencyData> GetCurrencyList();

		public abstract bool IsRevealed(string itemId);

		public abstract bool CanBuy(string itemId);

		public abstract bool Buy(string itemId);

		public abstract int GetRemainNumber(string itemId);

		public abstract string GetCostText(string itemId);

		public abstract Sprite GetCostIcon(string itemId);

		public abstract string GetConditionText(string itemId);

		public abstract bool IsConditionMet(string itemId);

		public abstract string GetStoryIdAfterBuy(string itemId);

		public abstract bool IsBuyBlockedByCondition(string itemId);
	}
}
