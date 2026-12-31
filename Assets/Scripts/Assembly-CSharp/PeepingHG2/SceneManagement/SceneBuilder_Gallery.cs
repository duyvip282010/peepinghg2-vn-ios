using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.Audio;
using LuXuan.SceneManagement;
using PeepingHG2.Manager;
using VContainer;

namespace PeepingHG2.SceneManagement
{
	public class SceneBuilder_Gallery : ISceneBuilder
	{
		private readonly SceneBuilderRepository _sceneBuilderContainer;

		private readonly ISceneCompositionRootLocator _sceneCompositionRootLocator;

		private readonly ISceneService _sceneService;

		private readonly ILAudioBankManager _audioBankManager;

		public bool IsLoadAndBuilding { get; private set; }

		public event Action<string> BeforeLoadAndBuild;

		public event Action<string> OnLoadAndBuild;

		public event Action<string> AfterLoadAndBuild;

		public SceneBuilder_Gallery(SceneBuilderRepository sceneBuilderContainer, ISceneCompositionRootLocator sceneCompositionRootLocator, IObjectResolver rootObjectResolver)
		{
			_sceneBuilderContainer = sceneBuilderContainer;
			_sceneCompositionRootLocator = sceneCompositionRootLocator;
			_sceneService = rootObjectResolver.Resolve<ISceneService>();
			_audioBankManager = rootObjectResolver.Resolve<ILAudioBankManager>();
		}

		public async UniTask BuildAsync(string sceneName)
		{
			await _audioBankManager.SwitchBankAsync(_sceneService.GetSceneAudioBanks(sceneName));
			await BuildGameplayCoreSystem();
			Singleton<PPGalleryApplication>.Instance.Initialize(this, _sceneService);
		}

		private async UniTask BuildGameplayCoreSystem()
		{
			string sceneName = _sceneService.GetSingleSceneName(SceneType.GameplayCore);
			await _sceneService.LoadSceneAsync_Additive(sceneName);
			SceneBuilder_GameplayCore gameplayCoreBuilder = _sceneBuilderContainer.GetSceneBuilder<SceneBuilder_GameplayCore>(SceneType.GameplayCore);
			await UniTask.Yield();
			await gameplayCoreBuilder.BuildAsync(sceneName);
		}

		public async UniTask LoadAndBuildAsync(string sceneName, bool playLeaveTransition = true, bool playEnterTransition = true, Action<string> beforeCallback = null, Action<string> onCallback = null, Action<string> afterCallback = null)
		{
			beforeCallback?.Invoke(sceneName);
			BeforeLoadAndBuild?.Invoke(sceneName);
			IsLoadAndBuilding = true;
			if (playLeaveTransition)
			{
				await _sceneService.PlayTransitionAsync_LeaveScene();
			}
			await _sceneService.LoadSceneAsync_Single(sceneName);
			await UniTask.Yield();
			try { await _sceneBuilderContainer.BuildSceneAsync(_sceneService.GetSceneType(sceneName), sceneName); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
			onCallback?.Invoke(sceneName);
			OnLoadAndBuild?.Invoke(sceneName);
			if (playEnterTransition)
			{
				await _sceneService.PlayTransitionAsync_EnterScene();
			}
			IsLoadAndBuilding = false;
			afterCallback?.Invoke(sceneName);
			AfterLoadAndBuild?.Invoke(sceneName);
		}
	}
}
