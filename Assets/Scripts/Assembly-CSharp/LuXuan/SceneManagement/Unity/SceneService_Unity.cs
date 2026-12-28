using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.AssetManagement;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace LuXuan.SceneManagement.Unity
{
	public sealed class SceneService_Unity : ISceneService
	{
		private readonly IAssetService _assetService;

		private readonly ISceneInfoCollection _infoCollection;

		private readonly ISceneTransition _sceneTransition;

		private readonly Dictionary<string, SceneInstance> _loadedScenes = new Dictionary<string, SceneInstance>();

		public static SceneTransitionContext SceneChangeTransitionContext = new SceneTransitionContext("ChangeScene");

		public SceneService_Unity(IAssetService assetService, ISceneInfoCollectionProvider sceneInfoCollectionProvider, ISceneTransition sceneTransition)
		{
			_assetService = assetService;
			_infoCollection = sceneInfoCollectionProvider.Get();
			_sceneTransition = sceneTransition;
		}

		public async UniTask LoadSceneAsync_Single(string sceneName)
		{
			_loadedScenes.Clear();
			Dictionary<string, SceneInstance> loadedScenes = _loadedScenes;
			loadedScenes[sceneName] = await _assetService.LoadSceneAsync(sceneName, LoadSceneMode.Single);
		}

		public async UniTask LoadSceneAsync_Additive(string sceneName)
		{
			if (!_loadedScenes.ContainsKey(sceneName))
			{
				Dictionary<string, SceneInstance> loadedScenes = _loadedScenes;
				loadedScenes[sceneName] = await _assetService.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
			}
		}

		public async UniTask UnloadSceneAsync(string sceneName)
		{
			if (_loadedScenes.TryGetValue(sceneName, out var value))
			{
				await _assetService.UnloadSceneAsync(value);
				_loadedScenes.Remove(sceneName);
			}
		}

		public async UniTask SwitchSceneAsync(params string[] sceneNames)
		{
			if (sceneNames.Length == 0)
			{
				return;
			}
			if (sceneNames.Length == 1)
			{
				await LoadSceneAsync_Single(sceneNames[0]);
				return;
			}
			IList<string> overlapSceneNames = new List<string>();
			foreach (string text in sceneNames)
			{
				if (_loadedScenes.ContainsKey(text))
				{
					overlapSceneNames.Add(text);
				}
			}
			IList<string> loadedSceneNamesCopy = new List<string>(_loadedScenes.Keys);
			foreach (string text2 in sceneNames)
			{
				if (!overlapSceneNames.Contains(text2))
				{
					await LoadSceneAsync_Additive(text2);
				}
			}
			foreach (string item in loadedSceneNamesCopy)
			{
				if (!overlapSceneNames.Contains(item))
				{
					await UnloadSceneAsync(item);
				}
			}
		}

		public UniTask PlayTransitionAsync_LeaveScene(CancellationToken cancellationToken = default(CancellationToken))
		{
			return _sceneTransition.LeaveSceneAsync(SceneChangeTransitionContext, cancellationToken);
		}

		public UniTask PlayTransitionAsync_EnterScene(CancellationToken cancellationToken = default(CancellationToken))
		{
			return _sceneTransition.EnterSceneAsync(SceneChangeTransitionContext, cancellationToken);
		}

		public SceneType GetSceneType(string sceneName)
		{
			return (_infoCollection.GetSceneInfo(sceneName) ?? throw new KeyNotFoundException("[SceneService_Unity.GetSceneType] 找不到場景名稱為 " + sceneName + " 的場景類型。")).SceneType;
		}

		public string GetSingleSceneName(SceneType sceneType)
		{
			if (sceneType == SceneType.Gameplay)
			{
				throw new KeyNotFoundException("[SceneService_Unity.GetSingleSceneName] 遊玩場景不是單一場景。");
			}
			return (_infoCollection.GetSceneInfo(sceneType) ?? throw new KeyNotFoundException(string.Format("[{0}.GetSingleSceneName] 找不到場景類型為 {1} 的場景名稱。", "SceneService_Unity", sceneType))).SceneName;
		}

		public string[] GetSceneAudioBanks(string sceneName)
		{
			return _infoCollection.GetSceneInfo(sceneName)?.AudioBanks;
		}

		public string[] GetSceneAdditiveScenes(string sceneName)
		{
			SceneInfo sceneInfo = _infoCollection.GetSceneInfo(sceneName);
			if (sceneInfo != null && sceneInfo.AdditiveScenes != null)
			{
				return sceneInfo.AdditiveScenes;
			}
			return Array.Empty<string>();
		}

		public string GetLoadedScene(SceneType sceneType)
		{
			string[] allLoadedScenes = GetAllLoadedScenes();
			foreach (string text in allLoadedScenes)
			{
				if (GetSceneType(text) == sceneType)
				{
					return text;
				}
			}
			return null;
		}

		public string[] GetAllLoadedScenes()
		{
			string[] array = new string[SceneManager.sceneCount];
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				array[i] = SceneManager.GetSceneAt(i).name;
			}
			return array;
		}
	}
}
