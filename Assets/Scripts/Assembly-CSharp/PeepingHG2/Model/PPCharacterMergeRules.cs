using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public static class PPCharacterMergeRules
	{
		public static readonly List<PPCharacterMergeRule> Rules = new List<PPCharacterMergeRule>
		{
			new PPCharacterMergeRule
			{
				SourceCharacterIdA = "TingTing",
				SourceCharacterIdB = "SupremeMatriach",
				MergedCharacterId = "Kato_Ting"
			}
		};

		public static PPCharacterMergeRule GetRuleByMergedId(string mergedCharacterId)
		{
			return Rules.FirstOrDefault((PPCharacterMergeRule x) => x.MergedCharacterId == mergedCharacterId);
		}
	}
}
