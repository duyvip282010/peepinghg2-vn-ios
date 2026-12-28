using System;

namespace PeepingHG2.Keyword
{
	public interface IKeywordCollectable
	{
		event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		void SetCollectableCondition(KeywordCollectableCondition condition);

		void CollectAllKeywords();
	}
}
