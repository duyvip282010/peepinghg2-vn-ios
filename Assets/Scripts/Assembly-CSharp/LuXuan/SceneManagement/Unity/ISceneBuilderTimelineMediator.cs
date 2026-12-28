using System;

namespace LuXuan.SceneManagement.Unity
{
	public interface ISceneBuilderTimelineMediator
	{
		bool IsLoadAndBuilding { get; }

		event Action<string> BeforeLoadAndBuild;

		event Action<string> OnLoadAndBuild;

		event Action<string> AfterLoadAndBuild;

		void LoadAndBuildAsync(string sceneName, bool playLeaveTransition = true, bool playEnterTransition = true, Action<string> beforeCallback = null, Action<string> onCallback = null, Action<string> afterCallback = null);
	}
}
