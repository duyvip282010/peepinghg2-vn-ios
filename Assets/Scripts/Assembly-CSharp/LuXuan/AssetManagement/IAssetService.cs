using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace LuXuan.AssetManagement
{
	public interface IAssetService
	{
		TObject LoadAssetSync<TObject>(string assetKey);

		IList<TObject> LoadAssetsSync<TObject>(IList<string> assetKeys, Action<TObject> onLoaded = null);

		UniTask<TObject> LoadAssetAsync<TObject>(string assetKey);

		UniTask<IList<TObject>> LoadAssetsAsync<TObject>(IList<string> assetKeys, Action<TObject> onLoaded = null);

		void ReleaseAsset<TObject>(TObject assetObject);

		GameObject InstantiatePrefabSync(string assetKey);

		TComponent InstantiatePrefabSyncByComponent<TComponent>(string assetKey) where TComponent : Component;

		UniTask<GameObject> InstantiatePrefabAsync(string assetKey);

		UniTask<TComponent> InstantiatePrefabAsyncByComponent<TComponent>(string assetKey) where TComponent : Component;

		UniTask<SceneInstance> LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single);

		UniTask<SceneInstance> LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single, Action<float> onPercentageChanged = null);

		UniTask UnloadSceneAsync(SceneInstance sceneInstance);
	}
}
