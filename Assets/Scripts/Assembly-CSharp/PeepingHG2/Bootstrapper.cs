using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.SceneManagement;
using LuXuan.SceneManagement.Unity;
using PeepingHG2.GameConfiguration;
using PeepingHG2.SaveSystem;
using PeepingHG2.SceneManagement;
using PeepingHG2.Steam;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public static class Bootstrapper
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ApplicationStart()
		{
			InitializeAppSettings();
			InitializePlugins();
		}

		private static void InitializeAppSettings()
		{
			QualitySettings.vSyncCount = 1;
			Application.targetFrameRate = 60;
		}

		private static void InitializePlugins()
		{
			InitializeUniTask();
			InitializeR3();
			InitializeDOTween();
			SteamManager.Initialize();
		}

		private static void InitializeUniTask()
		{
			PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();
			PlayerLoopHelper.Initialize(ref playerLoop);
		}

		private static void InitializeR3()
		{
		}

		private static void InitializeDOTween()
		{
			DOTween.Init().SetCapacity(500, 50);
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void FirstSceneLoaded()
		{
			ScreenAspectEnforcer.Install();
			LifetimeScope orCreateRootLifetimeScopeInstance = VContainerSettings.Instance.GetOrCreateRootLifetimeScopeInstance();
			orCreateRootLifetimeScopeInstance.Build();
			SROptions.OnStartup();
			PrepareScene(orCreateRootLifetimeScopeInstance.Container, SceneManager.GetActiveScene().name);
		}

		private static void PrepareScene(IObjectResolver rootContainer, string sceneName)
		{
			ISceneCompositionRootLocator sceneCompositionRootLocator = new SceneCompositionRootLocator();
			SceneBuilderRepository sceneBuilderRepository = new SceneBuilderRepository();
			sceneBuilderRepository.AddSceneBuilder(SceneType.Logo, new SceneBuilder_Logo(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			sceneBuilderRepository.AddSceneBuilder(SceneType.MainMenu, new SceneBuilder_MainMenu(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			sceneBuilderRepository.AddSceneBuilder(SceneType.Credits, new SceneBuilder_Credits(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			sceneBuilderRepository.AddSceneBuilder(SceneType.GameplayCore, new SceneBuilder_GameplayCore(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			sceneBuilderRepository.AddSceneBuilder(SceneType.Gameplay, new SceneBuilder_Gameplay(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			sceneBuilderRepository.AddSceneBuilder(SceneType.Gallery, new SceneBuilder_Gallery(sceneBuilderRepository, sceneCompositionRootLocator, rootContainer));
			ISceneService sceneService = rootContainer.Resolve<ISceneService>();
			FirstScenePreset(rootContainer, sceneService, sceneName);
			sceneBuilderRepository.BuildSceneAsync(sceneService.GetSceneType(sceneName), sceneName).Forget();
		}

		private static void FirstScenePreset(IObjectResolver rootContainer, ISceneService sceneService, string sceneName)
		{
			if (sceneService.GetSceneType(sceneName) == SceneType.Gameplay)
			{
				SaveService_Game saveService_Game = rootContainer.Resolve<SaveService_Game>();
				byte slotNumber = 0;
				if (saveService_Game.HasData(slotNumber))
				{
					saveService_Game.Load(slotNumber);
				}
			}
		}
	}
}
