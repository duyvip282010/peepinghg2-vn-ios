using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public static class PPSpinePrefabLoader
	{
		public static bool HasValidReference(AssetReferenceGameObject reference)
		{
			return reference?.RuntimeKeyIsValid() ?? false;
		}

		public static bool TryLoad(AssetReferenceGameObject reference, string debugId, out AsyncOperationHandle<GameObject> handle)
		{
			handle = default;
			if (!HasValidReference(reference))
			{
				PPLog.Error("[PPSpinePrefabLoader] 「" + debugId + "」沒有指定 prefab，請檢查設定資產。");
				return false;
			}
			handle = Addressables.LoadAssetAsync<GameObject>(reference);
			handle.WaitForCompletion();
			if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
			{
				return true;
			}
			PPLog.Error("[PPSpinePrefabLoader] 「" + debugId + "」 guid=" + (reference?.AssetGUID ?? "null") + " load failed: " + (handle.OperationException?.Message ?? handle.Status.ToString()));
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
			handle = default;
			return false;
		}

		public static AsyncOperationHandle<GameObject> LoadAsync(AssetReferenceGameObject reference)
		{
			return Addressables.LoadAssetAsync<GameObject>(reference);
		}

		public static void Release(ref AsyncOperationHandle<GameObject> handle)
		{
			if (!handle.IsValid())
			{
				handle = default;
				return;
			}
			AsyncOperationHandle<GameObject> handle2 = handle;
			handle = default;
			ReleaseNextFrame(handle2).Forget();
		}

		private static async UniTaskVoid ReleaseNextFrame(AsyncOperationHandle<GameObject> handle)
		{
			await UniTask.NextFrame();
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}
	}
}
