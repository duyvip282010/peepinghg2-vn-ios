using System;
using System.Collections.Generic;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedKeywordData
	{
		public string KeywordId;

		public bool IsNew;

		public List<SavedKeywordEntryData> Entries;
	}
}
