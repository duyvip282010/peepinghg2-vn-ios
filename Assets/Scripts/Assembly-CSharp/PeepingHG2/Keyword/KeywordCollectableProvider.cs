using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	public class KeywordCollectableProvider : IKeywordCollectableProvider
	{
		private readonly List<IKeywordCollectable> _keywordCollectables = new List<IKeywordCollectable>();

		public KeywordCollectableProvider(ISceneService sceneService, SceneType sceneType)
		{
			_keywordCollectables.AddRange(FindCollectablesInScene<KeywordCollector_TextMeshPro>(sceneService, sceneType));
			_keywordCollectables.AddRange(FindCollectablesInScene<KeywordCollector_Image>(sceneService, sceneType));
			_keywordCollectables.AddRange(FindCollectablesInScene<KeywordCollector_DialogueText>(sceneService, sceneType));
		}

		private IEnumerable<IKeywordCollectable> FindCollectablesInScene<T>(ISceneService sceneService, SceneType sceneType) where T : Component
		{
			T[] array = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			T[] array2 = array;
			foreach (T val in array2)
			{
				if (sceneType == sceneService.GetSceneType(val.gameObject.scene.name))
				{
					yield return val as IKeywordCollectable;
				}
			}
		}

		public IEnumerable<IKeywordCollectable> GetAll()
		{
			return _keywordCollectables;
		}

		public IEnumerable<T> GetAll<T>() where T : IKeywordCollectable
		{
			return _keywordCollectables.FindAll((IKeywordCollectable collectable) => collectable is T).ConvertAll((IKeywordCollectable collectable) => (T)collectable);
		}
	}
}
