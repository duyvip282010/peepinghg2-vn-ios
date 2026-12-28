using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPItemModel
	{
		public string ItemId { get; private set; }

		public bool IsShopItem { get; private set; }

		public string ItemName { get; private set; }

		public PPWorkState NeedWorkState { get; private set; }

		public int Number { get; private set; }

		public int SoldNumber { get; private set; }

		public int Price { get; private set; }

		public string DescKey { get; private set; }

		public string Desc { get; private set; }

		public List<string> ConditionIds { get; private set; }

		public bool IsHint { get; private set; }

		public bool IsSkill { get; private set; }

		public Sprite Img { get; private set; }

		public bool IsSoldOut => Number <= SoldNumber;

		public static PPItemModel Create(PPItemMeta meta)
		{
			return new PPItemModel(meta);
		}

		private PPItemModel(PPItemMeta meta)
		{
			ItemId = meta.ItemId;
			IsShopItem = meta.IsShopItem;
			ItemName = meta.ItemName;
			NeedWorkState = meta.NeedWorkState;
			Number = meta.Number;
			SoldNumber = 0;
			Price = meta.Price;
			DescKey = meta.DescKey;
			Desc = meta.Desc;
			ConditionIds = meta.ConditionIds;
			IsHint = meta.IsHint;
			IsSkill = meta.IsSkill;
			Img = meta.Img;
		}

		public void AddSoldNumber(int number)
		{
			SoldNumber += number;
		}

		public void ReloadSoldNumber(int number)
		{
			SoldNumber = number;
		}
	}
}
