using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "button_shop_meta", menuName = "PeepingHG2/按鈕商店設定")]
	public class PPButtonShopMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public bool SyncedAsDemo;

		[Tooltip("商店上方要顯示持有數的按鈕 item id，順序即顯示順序")]
		public List<string> CurrencyItemIds = new List<string> { "item_Button1", "item_Button2", "item_Button3", "item_Button4" };

		public List<PPButtonShopEntryMeta> Entries;
	}
}
