using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace LuXuan.AssetManagement.Unity
{
	public sealed class AssetService_Addressable : IAssetService
	{
		private readonly Dictionary<object, AsyncOperationHandle> _loadedHandles = new Dictionary<object, AsyncOperationHandle>();

		private const string _pathFormat_Scene = "Scenes/{0}.unity";

		public AssetService_Addressable()
		{
			InitializeAddressables();
		}

		private void InitializeAddressables()
		{
			((AsyncOperationHandle)Addressables.InitializeAsync(autoReleaseHandle: true)).WaitForCompletion();
		}

		public TObject LoadAssetSync<TObject>(string assetKey)
		{
			if (string.IsNullOrEmpty(assetKey))
			{
				return default;
			}
			try
			{
				AsyncOperationHandle<TObject> handle = Addressables.LoadAssetAsync<TObject>(assetKey);
				handle.WaitForCompletion();
				if (handle.Status == AsyncOperationStatus.Succeeded)
				{
					TObject result = handle.Result;
					AddLoadedHandle(result, handle);
					return result;
				}
				Debug.LogWarning("[AssetService] LoadAssetSync failed for key='" + assetKey + "': " + handle.OperationException?.Message);
				ReleaseAssetHandle(handle);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[AssetService] LoadAssetSync exception for key='" + assetKey + "': " + e.Message);
			}
			return default;
		}

		public IList<TObject> LoadAssetsSync<TObject>(IList<string> assetKeys, Action<TObject> onLoaded = null)
		{
			if (assetKeys == null || assetKeys.Count == 0)
			{
				return new List<TObject>();
			}
			try
			{
				AsyncOperationHandle<IList<TObject>> handle = Addressables.LoadAssetsAsync(assetKeys, onLoaded, Addressables.MergeMode.Union, releaseDependenciesOnFailure: false);
				handle.WaitForCompletion();
				if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
				{
					IList<TObject> result = handle.Result;
					AddLoadedHandle(result, handle);
					return result;
				}
				Debug.LogWarning("[AssetService] LoadAssetsSync failed for keys=[" + string.Join(",", assetKeys) + "]: " + handle.OperationException?.Message);
				ReleaseAssetHandle(handle);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[AssetService] LoadAssetsSync exception for keys=[" + string.Join(",", assetKeys) + "]: " + e.Message);
			}
			return new List<TObject>();
		}

		public async UniTask<TObject> LoadAssetAsync<TObject>(string assetKey)
		{
			AsyncOperationHandle<TObject> handle = Addressables.LoadAssetAsync<TObject>(assetKey);
			await handle;
			if (handle.Status == AsyncOperationStatus.Succeeded)
			{
				TObject result = handle.Result;
				AddLoadedHandle(result, handle);
				return result;
			}
			ReleaseAssetHandle(handle);
			return default;
		}

		public async UniTask<IList<TObject>> LoadAssetsAsync<TObject>(IList<string> assetKeys, Action<TObject> onLoaded = null)
		{
			AsyncOperationHandle<IList<TObject>> handle = Addressables.LoadAssetsAsync(assetKeys, onLoaded, releaseDependenciesOnFailure: true);
			await handle;
			if (handle.Status == AsyncOperationStatus.Succeeded)
			{
				IList<TObject> result = handle.Result;
				AddLoadedHandle(result, handle);
				return result;
			}
			ReleaseAssetHandle(handle);
			return null;
		}

		public void ReleaseAsset<TObject>(TObject assetObject)
		{
			if (assetObject != null && _loadedHandles.ContainsKey(assetObject))
			{
				ReleaseAssetHandle(_loadedHandles[assetObject]);
				_loadedHandles.Remove(assetObject);
			}
		}

		private void ReleaseAssetHandle(AsyncOperationHandle handle)
		{
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}

		private void AddLoadedHandle<TObject>(TObject assetObject, AsyncOperationHandle<TObject> handle)
		{
			if (assetObject != null && handle.IsValid())
			{
				if (_loadedHandles.ContainsKey(assetObject))
				{
					ReleaseAssetHandle(_loadedHandles[assetObject]);
					_loadedHandles.Remove(assetObject);
				}
				_loadedHandles.Add(assetObject, handle);
			}
		}

		public GameObject InstantiatePrefabSync(string assetKey)
		{
			AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync(assetKey);
			asyncOperationHandle.WaitForCompletion();
			return asyncOperationHandle.Result;
		}

		public TComponent InstantiatePrefabSyncByComponent<TComponent>(string assetKey) where TComponent : Component
		{
			AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync(assetKey);
			asyncOperationHandle.WaitForCompletion();
			return asyncOperationHandle.Result.GetComponent<TComponent>();
		}

		public async UniTask<GameObject> InstantiatePrefabAsync(string assetKey)
		{
			AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(assetKey);
			await handle;
			return handle.Result;
		}

		public async UniTask<TComponent> InstantiatePrefabAsyncByComponent<TComponent>(string assetKey) where TComponent : Component
		{
			AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(assetKey);
			await handle;
			return handle.Result.GetComponent<TComponent>();
		}

		public async UniTask<SceneInstance> LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
		{
			AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync($"Scenes/{sceneName}.unity", loadSceneMode);
			await handle;
			return handle.Result;
		}

		public async UniTask<SceneInstance> LoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode = LoadSceneMode.Single, Action<float> onPercentageChanged = null)
		{
			AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync($"Scenes/{sceneName}.unity", loadSceneMode);
			while (!handle.IsDone)
			{
				onPercentageChanged?.Invoke(handle.PercentComplete);
				await UniTask.Yield(PlayerLoopTiming.Update);
			}
			await handle;
			return handle.Result;
		}

		public UniTask UnloadSceneAsync(SceneInstance sceneInstance)
		{
			return Addressables.UnloadSceneAsync(sceneInstance).ToUniTask();
		}
	}
}
