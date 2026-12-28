using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace LuXuan.SceneManagement
{
	public class SceneBuilderRepository
	{
		private readonly Dictionary<SceneType, ISceneBuilder> _sceneBuilders = new Dictionary<SceneType, ISceneBuilder>();

		public void AddSceneBuilder(SceneType sceneType, ISceneBuilder sceneBuilder)
		{
			_sceneBuilders.Add(sceneType, sceneBuilder);
		}

		public void RemoveSceneBuilder(SceneType sceneType, ISceneBuilder sceneBuilder)
		{
			_sceneBuilders.Remove(sceneType);
		}

		public T GetSceneBuilder<T>(SceneType sceneType) where T : ISceneBuilder
		{
			return (T)_sceneBuilders[sceneType];
		}

		public UniTask BuildSceneAsync(SceneType sceneType, string sceneName)
		{
			return _sceneBuilders[sceneType].BuildAsync(sceneName);
		}
	}
}
