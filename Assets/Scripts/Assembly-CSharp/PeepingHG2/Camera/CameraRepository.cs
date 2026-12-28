using System.Collections.Generic;
using LuXuan.SceneManagement;

namespace PeepingHG2.Camera
{
	public class CameraRepository<T>
	{
		private readonly Dictionary<SceneType, List<T>> _camDict = new Dictionary<SceneType, List<T>>();

		public void Add(SceneType sceneType, T item)
		{
			if (!_camDict.ContainsKey(sceneType))
			{
				_camDict.Add(sceneType, new List<T>());
			}
			_camDict[sceneType].Add(item);
		}

		public void AddRange(SceneType sceneType, IEnumerable<T> items)
		{
			if (!_camDict.ContainsKey(sceneType))
			{
				_camDict.Add(sceneType, new List<T>());
			}
			_camDict[sceneType].AddRange(items);
		}

		public void Remove(SceneType sceneType, T item)
		{
			if (_camDict.ContainsKey(sceneType))
			{
				_camDict[sceneType].Remove(item);
			}
		}

		public void RemoveBySceneType(SceneType sceneType)
		{
			if (_camDict.ContainsKey(sceneType))
			{
				_camDict.Remove(sceneType);
			}
		}

		public bool Contains(SceneType sceneType, T item)
		{
			if (_camDict.ContainsKey(sceneType))
			{
				return _camDict[sceneType].Contains(item);
			}
			return false;
		}

		public IEnumerable<T> Get(SceneType sceneType)
		{
			return _camDict[sceneType];
		}

		public void Clear()
		{
			_camDict.Clear();
		}
	}
}
