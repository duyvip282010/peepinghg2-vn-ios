using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.SceneManagement
{
	public interface ISceneBuilder
	{
		bool IsLoadAndBuilding { get; }

		event Action<string> BeforeLoadAndBuild;

		event Action<string> OnLoadAndBuild;

		event Action<string> AfterLoadAndBuild;

		UniTask BuildAsync(string sceneName);

		UniTask LoadAndBuildAsync(string sceneName, bool playLeaveTransition = true, bool playEnterTransition = true, Action<string> beforeCallback = null, Action<string> onCallback = null, Action<string> afterCallback = null);
	}
}
