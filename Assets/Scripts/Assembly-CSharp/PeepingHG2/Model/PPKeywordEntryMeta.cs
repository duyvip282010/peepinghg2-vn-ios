using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPKeywordEntryMeta
	{
		public string Key;

		public string DescKey;

		public string RowGroup;

		public PPKeywordEntryMeta(string key, string descKey)
			: this(key, descKey, null)
		{
		}

		public PPKeywordEntryMeta(string key, string descKey, string rowGroup)
		{
			Key = key;
			DescKey = descKey;
			RowGroup = rowGroup;
		}
	}
}
