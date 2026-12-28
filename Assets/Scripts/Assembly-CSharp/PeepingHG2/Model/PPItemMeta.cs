using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPItemMeta
	{
		public string ItemId;

		public bool IsShopItem;

		public string ItemName;

		public PPWorkState NeedWorkState;

		public int Number;

		public int Price;

		public string DescKey;

		[TextArea(3, 10)]
		public string Desc;

		public List<string> ConditionIds;

		public bool IsHint;

		public bool IsSkill;

		public Sprite Img;

		public PPItemMeta(PPItemRawData rawData, PPWorkState needWorkState)
		{
			ItemId = rawData.item_id;
			IsShopItem = rawData.isShopItem;
			ItemName = rawData.item_name;
			NeedWorkState = needWorkState;
			Number = rawData.number;
			Price = rawData.price;
			DescKey = rawData.desc_key;
			Desc = rawData.desc;
			ConditionIds = rawData.condition_ids.ToTrimmedList();
			IsHint = rawData.isHint;
			IsSkill = rawData.isSkill;
		}
	}
}
