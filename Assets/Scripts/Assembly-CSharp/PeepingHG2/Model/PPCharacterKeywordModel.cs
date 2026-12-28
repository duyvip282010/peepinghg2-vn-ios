using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPCharacterKeywordModel
	{
		public string CharacterId;

		public List<PPKeyGroupKeywordModel> KeyGroups;

		public static PPCharacterKeywordModel Create(string characterId)
		{
			return new PPCharacterKeywordModel(characterId);
		}

		public static PPCharacterKeywordModel Create(PPCharacterKeywordMeta characterKeywordMeta)
		{
			return new PPCharacterKeywordModel(characterKeywordMeta);
		}

		private PPCharacterKeywordModel(string characterId)
		{
			CharacterId = characterId;
			KeyGroups = new List<PPKeyGroupKeywordModel>();
		}

		private PPCharacterKeywordModel(PPCharacterKeywordMeta characterKeywordMeta)
		{
			CharacterId = characterKeywordMeta.CharacterId;
			KeyGroups = new List<PPKeyGroupKeywordModel>();
			foreach (PPKeyGroupKeywordMeta keyGroupKeyword in characterKeywordMeta.KeyGroupKeywords)
			{
				KeyGroups.Add(PPKeyGroupKeywordModel.Create(keyGroupKeyword, this));
			}
		}

		public bool HasKeyword()
		{
			return KeyGroups.Any((PPKeyGroupKeywordModel x) => x.Keywords.Count > 0);
		}

		public bool HasNewKeywords()
		{
			return KeyGroups.Any((PPKeyGroupKeywordModel x) => x.HasNewKeywords());
		}
	}
}
