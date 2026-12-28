using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPKeyGroupKeywordMeta
	{
		public bool IsFoldoutForEditor;

		public string KeyGroupType;

		public List<PPKeywordEntryMeta> Keywords;

		public PPKeyGroupKeywordMeta(string keyGroupType)
		{
			KeyGroupType = keyGroupType;
			Keywords = new List<PPKeywordEntryMeta>();
		}
	}
}
