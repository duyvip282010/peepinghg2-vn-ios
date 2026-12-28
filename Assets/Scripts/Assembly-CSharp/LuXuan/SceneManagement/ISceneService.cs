using System.Threading;
using Cysharp.Threading.Tasks;

namespace LuXuan.SceneManagement
{
	public interface ISceneService
	{
		UniTask LoadSceneAsync_Single(string sceneName);

		UniTask LoadSceneAsync_Additive(string sceneName);

		UniTask UnloadSceneAsync(string sceneName);

		UniTask SwitchSceneAsync(params string[] sceneNames);

		UniTask PlayTransitionAsync_LeaveScene(CancellationToken cancellationToken = default(CancellationToken));

		UniTask PlayTransitionAsync_EnterScene(CancellationToken cancellationToken = default(CancellationToken));

		SceneType GetSceneType(string sceneName);

		string GetSingleSceneName(SceneType sceneType);

		string[] GetSceneAudioBanks(string sceneName);

		string[] GetSceneAdditiveScenes(string sceneName);

		string GetLoadedScene(SceneType sceneType);

		string[] GetAllLoadedScenes();
	}
}
