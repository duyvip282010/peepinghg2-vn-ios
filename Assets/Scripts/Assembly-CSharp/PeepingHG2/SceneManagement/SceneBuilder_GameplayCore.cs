using System;
using Cysharp.Threading.Tasks;
using LuXuan.Audio;
using LuXuan.SceneManagement;
using PeepingHG2.View;
using VContainer;

namespace PeepingHG2.SceneManagement
{
	public class SceneBuilder_GameplayCore : ISceneBuilder
	{
		private readonly SceneBuilderRepository _sceneBuilderContainer;

		private readonly ISceneCompositionRootLocator _sceneCompositionRootLocator;

		private readonly ISceneService _sceneService;

		private readonly ILAudioBankManager _audioBankManager;

		public bool IsLoadAndBuilding { get; private set; }

		public event Action<string> BeforeLoadAndBuild;

		public event Action<string> OnLoadAndBuild;

		public event Action<string> AfterLoadAndBuild;

		public SceneBuilder_GameplayCore(SceneBuilderRepository sceneBuilderContainer, ISceneCompositionRootLocator sceneCompositionRootLocator, IObjectResolver rootObjectResolver)
		{
			_sceneBuilderContainer = sceneBuilderContainer;
			_sceneCompositionRootLocator = sceneCompositionRootLocator;
			_sceneService = rootObjectResolver.Resolve<ISceneService>();
			_audioBankManager = rootObjectResolver.Resolve<ILAudioBankManager>();
		}

		public async UniTask BuildAsync(string sceneName)
		{
			await _audioBankManager.LoadBankAsync(_sceneService.GetSceneAudioBanks(sceneName));
			BuildInternal();
		}

		private void BuildInternal()
		{
			LifetimeScope_GameplayCore compositionRoot = _sceneCompositionRootLocator.GetCompositionRoot<LifetimeScope_GameplayCore>();
			compositionRoot.SetSceneBuilder(this);
			compositionRoot.Build();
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
			SceneType sceneType = _sceneService.GetSceneType(sceneName);
			if (sceneType != SceneType.Gameplay)
			{
				await LoadAndBuildAsync_Other(sceneType, sceneName);
			}
			else
			{
				await LoadAndBuildAsync_Gameplay(sceneName);
			}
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

		private async UniTask LoadAndBuildAsync_Gameplay(string sceneName)
		{
			SceneBuilder_Gameplay gameplaySceneBuilder = _sceneBuilderContainer.GetSceneBuilder<SceneBuilder_Gameplay>(SceneType.Gameplay);
			string currentSceneName = _sceneService.GetLoadedScene(SceneType.Gameplay);
			await gameplaySceneBuilder.UnloadAdditiveScenesAsync(currentSceneName);
			await _sceneService.UnloadSceneAsync(currentSceneName);
			_audioBankManager.UnloadBank(_sceneService.GetSceneAudioBanks(currentSceneName));
			await _sceneService.LoadSceneAsync_Additive(sceneName);
			await _audioBankManager.LoadBankAsync(_sceneService.GetSceneAudioBanks(sceneName));
			await gameplaySceneBuilder.LoadAdditiveScenesAsync(sceneName);
			gameplaySceneBuilder.BuildInternal();
			await PPCharacterCGView.WaitForPreloadAsync();
			await PPDialoguePortraitView.WaitForPreloadAsync();
		}

		private async UniTask LoadAndBuildAsync_Other(SceneType sceneType, string sceneName)
		{
			UnityEngine.Debug.Log($"[SCENE-FLOW] LoadSingle start: {sceneName} ({sceneType})");
			await _sceneService.LoadSceneAsync_Single(sceneName);
			await UniTask.Yield();
			// Reclaim MainMenu memory BEFORE additive GameplayCore + OpeningCinematic load on iPhone 7 Plus (3GB RAM).
			UnityEngine.Debug.Log($"[SCENE-FLOW] Reclaiming unused assets after {sceneName}");
			var unloadOp = UnityEngine.Resources.UnloadUnusedAssets();
			while (unloadOp != null && !unloadOp.isDone) await UniTask.Yield();
			GC.Collect();
			await UniTask.Yield();
			UnityEngine.Debug.Log($"[SCENE-FLOW] BuildSceneAsync start: {sceneName}");
			try { await _sceneBuilderContainer.BuildSceneAsync(sceneType, sceneName); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
			UnityEngine.Debug.Log($"[SCENE-FLOW] BuildSceneAsync done: {sceneName}");
		}
	}
}
