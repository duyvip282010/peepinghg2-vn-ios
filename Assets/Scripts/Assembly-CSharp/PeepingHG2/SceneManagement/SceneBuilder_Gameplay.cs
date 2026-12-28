using System;
using Cysharp.Threading.Tasks;
using LuXuan.Audio;
using LuXuan.SceneManagement;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using VContainer;

namespace PeepingHG2.SceneManagement
{
	public class SceneBuilder_Gameplay : ISceneBuilder
	{
		private readonly SceneBuilderRepository _sceneBuilderContainer;

		private readonly ISceneCompositionRootLocator _sceneCompositionRootLocator;

		private readonly ISceneService _sceneService;

		private readonly ILAudioBankManager _audioBankManager;

		private readonly SaveService_Game _gameSave;

		public bool IsLoadAndBuilding { get; private set; }

		public event Action<string> BeforeLoadAndBuild;

		public event Action<string> OnLoadAndBuild;

		public event Action<string> AfterLoadAndBuild;

		public SceneBuilder_Gameplay(SceneBuilderRepository sceneBuilderContainer, ISceneCompositionRootLocator sceneCompositionRootLocator, IObjectResolver rootObjectResolver)
		{
			_sceneBuilderContainer = sceneBuilderContainer;
			_sceneCompositionRootLocator = sceneCompositionRootLocator;
			_sceneService = rootObjectResolver.Resolve<ISceneService>();
			_gameSave = rootObjectResolver.Resolve<SaveService_Game>();
			_audioBankManager = rootObjectResolver.Resolve<ILAudioBankManager>();
		}

		public async UniTask BuildAsync(string sceneName)
		{
			await _audioBankManager.SwitchBankAsync(_sceneService.GetSceneAudioBanks(sceneName));
			await BuildGameplayCoreSystem();
			await LoadAdditiveScenesAsync(sceneName);
			BuildInternal();
			await PPCharacterCGView.WaitForPreloadAsync();
			await PPDialoguePortraitView.WaitForPreloadAsync();
		}

		internal void BuildInternal()
		{
			_sceneCompositionRootLocator.GetCompositionRoot<LifetimeScope_Gameplay>().Build();
			_gameSave.ApplyAllSaverData();
		}

		private async UniTask BuildGameplayCoreSystem()
		{
			string sceneName = _sceneService.GetSingleSceneName(SceneType.GameplayCore);
			await _sceneService.LoadSceneAsync_Additive(sceneName);
			SceneBuilder_GameplayCore gameplayCoreBuilder = _sceneBuilderContainer.GetSceneBuilder<SceneBuilder_GameplayCore>(SceneType.GameplayCore);
			await UniTask.Yield();
			await gameplayCoreBuilder.BuildAsync(sceneName);
		}

		internal async UniTask LoadAdditiveScenesAsync(string sceneName)
		{
			string[] sceneAdditiveScenes = _sceneService.GetSceneAdditiveScenes(sceneName);
			foreach (string sceneName2 in sceneAdditiveScenes)
			{
				await _sceneService.LoadSceneAsync_Additive(sceneName2);
				await UniTask.Yield();
			}
		}

		internal async UniTask UnloadAdditiveScenesAsync(string sceneName)
		{
			string[] sceneAdditiveScenes = _sceneService.GetSceneAdditiveScenes(sceneName);
			foreach (string sceneName2 in sceneAdditiveScenes)
			{
				await _sceneService.UnloadSceneAsync(sceneName2);
			}
		}

		public UniTask LoadAndBuildAsync(string sceneName, bool playLeaveTransition = true, bool playEnterTransition = true, Action<string> beforeCallback = null, Action<string> onCallback = null, Action<string> afterCallback = null)
		{
			return _sceneBuilderContainer.GetSceneBuilder<SceneBuilder_GameplayCore>(SceneType.GameplayCore).LoadAndBuildAsync(sceneName, playLeaveTransition, playEnterTransition, CompositeBeforeCallback, CompositeOnCallback, CompositeAfterCallback);
			void CompositeAfterCallback(string obj)
			{
				afterCallback?.Invoke(obj);
				AfterLoadAndBuild?.Invoke(obj);
			}
			void CompositeBeforeCallback(string obj)
			{
				beforeCallback?.Invoke(obj);
				BeforeLoadAndBuild?.Invoke(obj);
			}
			void CompositeOnCallback(string obj)
			{
				onCallback?.Invoke(obj);
				OnLoadAndBuild?.Invoke(obj);
			}
		}
	}
}
