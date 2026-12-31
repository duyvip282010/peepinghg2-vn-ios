using System;
using Cysharp.Threading.Tasks;
using LuXuan.Audio;
using LuXuan.SceneManagement;
using PeepingHG2.SaveSystem;
using VContainer;

namespace PeepingHG2.SceneManagement
{
	public class SceneBuilder_MainMenu : ISceneBuilder
	{
		private readonly SceneBuilderRepository _sceneBuilderContainer;

		private readonly ISceneCompositionRootLocator _sceneCompositionRootLocator;

		private readonly ISceneService _sceneService;

		private readonly ILAudioBankManager _audioBankManager;

		private readonly SaveService_Config _configSave;

		private readonly SaveService_Game _gameSave;

		public bool IsLoadAndBuilding { get; private set; }

		public event Action<string> BeforeLoadAndBuild;

		public event Action<string> OnLoadAndBuild;

		public event Action<string> AfterLoadAndBuild;

		public SceneBuilder_MainMenu(SceneBuilderRepository sceneBuilderContainer, ISceneCompositionRootLocator sceneCompositionRootLocator, IObjectResolver rootObjectResolver)
		{
			_sceneBuilderContainer = sceneBuilderContainer;
			_sceneCompositionRootLocator = sceneCompositionRootLocator;
			_sceneService = rootObjectResolver.Resolve<ISceneService>();
			_audioBankManager = rootObjectResolver.Resolve<ILAudioBankManager>();
			_configSave = rootObjectResolver.Resolve<SaveService_Config>();
			_gameSave = rootObjectResolver.Resolve<SaveService_Game>();
		}

		public async UniTask BuildAsync(string sceneName)
		{
			try { await _audioBankManager.SwitchBankAsync(_sceneService.GetSceneAudioBanks(sceneName)); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
			BuildInternal();
		}

		private void BuildInternal()
		{
			LifetimeScope_MainMenu compositionRoot = _sceneCompositionRootLocator.GetCompositionRoot<LifetimeScope_MainMenu>();
			compositionRoot.SetSceneBuilder(this);
			compositionRoot.Build();
			try { _configSave.ApplyAllSaverData(); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
			try { _gameSave.ClearRecordData(); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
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
			if (playLeaveTransition)
			{
				SceneLoadingBoost.Begin();
			}
			try
			{
				await _sceneService.LoadSceneAsync_Single(sceneName);
				await UniTask.Yield();
				try { await _sceneBuilderContainer.BuildSceneAsync(_sceneService.GetSceneType(sceneName), sceneName); } catch (Exception e) { UnityEngine.Debug.LogException(e); }
				onCallback?.Invoke(sceneName);
				OnLoadAndBuild?.Invoke(sceneName);
			}
			finally
			{
				SceneLoadingBoost.End();
			}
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
