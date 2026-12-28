using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "items_meta", menuName = "PeepingHG2/物品設定")]
	public class PPItemsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public bool SyncedAsDemo;

		public List<PPItemMeta> Items;

		public List<PPItemMeta> ScopedOutItems;
	}
}
