using System.Collections.Generic;

namespace PeepingHG2.Keyword
{
	public class KeywordCollectableLoader
	{
		private readonly IKeywordRepository _keywordRepository;

		private readonly IKeywordCollectableRepository _collectableRepository;

		private readonly IKeywordCollectableProvider _collectableProvider;

		public KeywordCollectableLoader(IKeywordRepository keywordRepository, IKeywordCollectableRepository keywordCollectableRepository, IKeywordCollectableProvider keywordCollectableProvider)
		{
			_keywordRepository = keywordRepository;
			_collectableRepository = keywordCollectableRepository;
			_collectableProvider = keywordCollectableProvider;
			Load();
		}

		public void Load()
		{
			IEnumerable<IKeywordCollectable> all = _collectableProvider.GetAll();
			foreach (IKeywordCollectable item in all)
			{
				item.SetCollectableCondition(_keywordRepository.ContainsKeyword);
			}
			_collectableRepository.AddRange(all);
		}
	}
}
