using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPKeyGroupKeywordModel
	{
		public string KeyGroupType;

		public List<PPKeywordModel> Keywords;

		public PPCharacterKeywordModel CharacterKeyword { get; private set; }

		public static PPKeyGroupKeywordModel Create(string keyGroupType, PPCharacterKeywordModel characterKeyword)
		{
			return new PPKeyGroupKeywordModel(keyGroupType, characterKeyword);
		}

		public static PPKeyGroupKeywordModel Create(PPKeyGroupKeywordMeta keyGroupKeywordMeta, PPCharacterKeywordModel characterKeyword)
		{
			return new PPKeyGroupKeywordModel(keyGroupKeywordMeta, characterKeyword);
		}

		private PPKeyGroupKeywordModel(string keyGroupType, PPCharacterKeywordModel characterKeyword)
		{
			KeyGroupType = keyGroupType;
			CharacterKeyword = characterKeyword;
			Keywords = new List<PPKeywordModel>();
		}

		private PPKeyGroupKeywordModel(PPKeyGroupKeywordMeta keyGroupKeywordMeta, PPCharacterKeywordModel characterKeyword)
		{
			KeyGroupType = keyGroupKeywordMeta.KeyGroupType;
			CharacterKeyword = characterKeyword;
			Keywords = keyGroupKeywordMeta.Keywords.ConvertAll((PPKeywordEntryMeta entry) => PPKeywordModel.Create(entry.Key, entry.DescKey, entry.RowGroup, this));
		}

		public bool HasNewKeywords()
		{
			return Keywords.Any((PPKeywordModel x) => x.IsNew);
		}
	}
}
