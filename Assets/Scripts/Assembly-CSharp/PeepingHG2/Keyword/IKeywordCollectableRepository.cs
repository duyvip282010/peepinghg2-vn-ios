using System;
using System.Collections.Generic;

namespace PeepingHG2.Keyword
{
	public interface IKeywordCollectableRepository
	{
		event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		void Add(IKeywordCollectable collectable);

		void AddRange(IEnumerable<IKeywordCollectable> collectables);

		void Remove(IKeywordCollectable collectable);

		void RemoveRange(IEnumerable<IKeywordCollectable> collectables);

		bool Contains(IKeywordCollectable collectable);

		void Clear();

		IEnumerable<IKeywordCollectable> GetAll();
	}
}
