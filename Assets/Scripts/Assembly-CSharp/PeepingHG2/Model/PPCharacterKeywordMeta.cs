using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCharacterKeywordMeta
	{
		public string CharacterId;

		public bool IsFoldoutForEditor;

		public List<PPKeyGroupKeywordMeta> KeyGroupKeywords;

		public PPCharacterKeywordMeta(string characterId)
		{
			CharacterId = characterId;
			KeyGroupKeywords = new List<PPKeyGroupKeywordMeta>();
		}
	}
}
