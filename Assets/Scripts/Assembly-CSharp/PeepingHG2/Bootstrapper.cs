using System;
using System.Collections;
using System.IO;
using System.Text;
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
using UnityEngine.UI;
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
			// Defer heavy synchronous VContainer/Localization/Addressables boot until after Frame 1
			// so Logo + MOD/II/KT + live boot progress ALWAYS render immediately on iOS (never black!).
			var go = new GameObject("[BootRunner]");
			UnityEngine.Object.DontDestroyOnLoad(go);
			go.AddComponent<BootRunner>();
		}

		private sealed class BootRunner : MonoBehaviour
		{
			private GameObject _hudCanvasGo;
			private Text _hudText;
			private string _crumbPath;

			private void Crumb(string msg)
			{
				if (_hudText != null) _hudText.text = "[BOOT v13] " + msg;
				try
				{
					if (!string.IsNullOrEmpty(_crumbPath))
						File.AppendAllText(_crumbPath, msg + "\n", Encoding.UTF8);
				}
				catch { }
			}

			private void BuildHud()
			{
				try
				{
					_hudCanvasGo = new GameObject("BootHudCanvas");
					_hudCanvasGo.transform.SetParent(transform, false);
					var canvas = _hudCanvasGo.AddComponent<Canvas>();
					canvas.renderMode = RenderMode.ScreenSpaceOverlay;
					canvas.sortingOrder = 32005;
					var scaler = _hudCanvasGo.AddComponent<CanvasScaler>();
					scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
					scaler.referenceResolution = new Vector2(1920f, 1080f);
					scaler.matchWidthOrHeight = 0.5f;

					var bgGo = new GameObject("Bg");
					bgGo.transform.SetParent(_hudCanvasGo.transform, false);
					var brt = bgGo.AddComponent<RectTransform>();
					brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 1f);
					brt.pivot = new Vector2(0.5f, 1f);
					brt.anchoredPosition = new Vector2(0f, -24f);
					brt.sizeDelta = new Vector2(1180f, 64f);
					var bg = bgGo.AddComponent<Image>();
					bg.color = new Color(0f, 0f, 0f, 0.72f);
					bg.raycastTarget = false;

					var txtGo = new GameObject("Txt");
					txtGo.transform.SetParent(bgGo.transform, false);
					var trt = txtGo.AddComponent<RectTransform>();
					trt.anchorMin = Vector2.zero;
					trt.anchorMax = Vector2.one;
					trt.offsetMin = new Vector2(16f, 4f);
					trt.offsetMax = new Vector2(-16f, -4f);
					_hudText = txtGo.AddComponent<Text>();
					_hudText.font = Resources.Load<Font>("BeVietnamPro-Regular") ?? Font.CreateDynamicFontFromOSFont("Arial", 26);
					_hudText.fontSize = 26;
					_hudText.color = new Color(1f, 0.9f, 0.4f, 1f);
					_hudText.alignment = TextAnchor.MiddleCenter;
					_hudText.raycastTarget = false;
					_hudText.text = "[BOOT v13] 0/6 Rendering Frame 1...";
				}
				catch { }
			}

			private IEnumerator Start()
			{
				try { _crumbPath = Path.Combine(Application.persistentDataPath, "ios_v13_boot.txt"); } catch { }
				BuildHud();
				Crumb("after_scene_load_frame0");
				// Guarantee Frame 1 draws on screen before running any synchronous init!
				yield return null;

				try
				{
					Crumb("1/6 ScreenAspectEnforcer...");
					ScreenAspectEnforcer.Install();
				}
				catch (Exception e) { Debug.LogException(e); }
				yield return null;

				LifetimeScope rootScope = null;
				try
				{
					Crumb("2/6 GetOrCreateRootLifetimeScope...");
					rootScope = VContainerSettings.Instance.GetOrCreateRootLifetimeScopeInstance();
				}
				catch (Exception e)
				{
					Crumb("2/6 FAIL: " + e.Message);
					Debug.LogException(e);
					yield break;
				}
				yield return null;

				try
				{
					Crumb("3/6 RootLifetimeScope.Build (Addressables + Loc)...");
					rootScope.Build();
				}
				catch (Exception e)
				{
					Crumb("3/6 FAIL: " + e.Message);
					Debug.LogException(e);
					yield break;
				}
				yield return null;

				try
				{
					Crumb("4/6 SROptions.OnStartup...");
					SROptions.OnStartup();
				}
				catch (Exception e) { Debug.LogException(e); }
				yield return null;

				try
				{
					Crumb("5/6 PrepareScene(" + SceneManager.GetActiveScene().name + ")...");
					PrepareScene(rootScope.Container, SceneManager.GetActiveScene().name);
				}
				catch (Exception e)
				{
					Crumb("5/6 FAIL: " + e.Message);
					Debug.LogException(e);
					yield break;
				}

				Crumb("6/6 OK!");
				yield return new WaitForSeconds(0.5f);
				if (_hudCanvasGo != null) UnityEngine.Object.Destroy(_hudCanvasGo);
				UnityEngine.Object.Destroy(gameObject);
			}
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
