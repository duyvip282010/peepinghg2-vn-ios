using System;
using System.Collections.Generic;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedInventoryData
	{
		public List<string> BagItemIds = new List<string>();

		public List<int> BagItemCounts = new List<int>();

		public List<string> SoldItemIds = new List<string>();

		public List<int> SoldItemCounts = new List<int>();
	}
}
