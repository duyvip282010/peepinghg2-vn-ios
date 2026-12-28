using System;
using System.Collections.Generic;

namespace PeepingHG2.Keyword
{
	public class KeywordCollectableRepository : IKeywordCollectableRepository
	{
		private readonly List<IKeywordCollectable> _keywordCollectables = new List<IKeywordCollectable>();

		public event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		public void Add(IKeywordCollectable collectable)
		{
			_keywordCollectables.Add(collectable);
			collectable.OnKeywordCollected += OnKeywordCollectedHandler;
		}

		public void AddRange(IEnumerable<IKeywordCollectable> collectables)
		{
			_keywordCollectables.AddRange(collectables);
			foreach (IKeywordCollectable collectable in collectables)
			{
				collectable.OnKeywordCollected += OnKeywordCollectedHandler;
			}
		}

		public void Remove(IKeywordCollectable collectable)
		{
			collectable.OnKeywordCollected -= OnKeywordCollectedHandler;
			_keywordCollectables.Remove(collectable);
		}

		public void RemoveRange(IEnumerable<IKeywordCollectable> collectables)
		{
			foreach (IKeywordCollectable collectable in collectables)
			{
				collectable.OnKeywordCollected -= OnKeywordCollectedHandler;
				_keywordCollectables.Remove(collectable);
			}
		}

		public bool Contains(IKeywordCollectable collectable)
		{
			return _keywordCollectables.Contains(collectable);
		}

		public void Clear()
		{
			foreach (IKeywordCollectable keywordCollectable in _keywordCollectables)
			{
				keywordCollectable.OnKeywordCollected -= OnKeywordCollectedHandler;
			}
			_keywordCollectables.Clear();
		}

		public IEnumerable<IKeywordCollectable> GetAll()
		{
			return _keywordCollectables;
		}

		private void OnKeywordCollectedHandler(string keyword, KeywordCollectedEffectDto effectDto)
		{
			OnKeywordCollected?.Invoke(keyword, effectDto);
		}
	}
}
