using System;
using Cysharp.Threading.Tasks;
using PeepingHG2.Event;
using PeepingHG2.SceneManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PeepingHG2.View.LaserPointerGame
{
	public static class PPLaserSceneLoader
	{
		private const string k_SceneAddress = "Scenes/Rin_Room_LaserGame.unity";

		private const int k_CoverSortingOrder = 1000;

		private const float k_FadeDuration = 0.2f;

		private const int k_ContextReadyTimeoutFrames = 120;

		private static AsyncOperationHandle<SceneInstance> s_Handle;

		private static bool s_IsOpening;

		public static bool IsOpening => s_IsOpening;

		public static async UniTask OpenAsync(Action openPage, PPSimpleEvent onShown)
		{
			if (s_IsOpening)
			{
				return;
			}
			s_IsOpening = true;
			GameObject cover = CreateCover(out var coverGroup);
			try
			{
				await FadeAsync(coverGroup, 0f, 1f);
				SceneLoadingBoost.Begin();
				bool flag;
				try
				{
					flag = await LoadAsync();
				}
				finally
				{
					SceneLoadingBoost.End();
				}
				if (flag)
				{
					openPage?.Invoke();
					await UniTask.DelayFrame(2);
				}
				else
				{
					PPLog.Error("[PPLaserSceneLoader] 3D 場景 Scenes/Rin_Room_LaserGame.unity 載入失敗或找不到 PPLaserPointerGameContext，不開雷射筆頁面（檢查 Addressables 是否有重建）");
				}
				await FadeAsync(coverGroup, 1f, 0f);
			}
			finally
			{
				if (cover != null)
				{
					UnityEngine.Object.Destroy(cover);
				}
				s_IsOpening = false;
			}
			onShown?.Invoke();
		}

		private static async UniTask<bool> LoadAsync()
		{
			if (IsContextReady())
			{
				return true;
			}
			if (!s_Handle.IsValid())
			{
				s_Handle = Addressables.LoadSceneAsync("Scenes/Rin_Room_LaserGame.unity", LoadSceneMode.Additive);
			}
			await s_Handle;
			if (s_Handle.Status != AsyncOperationStatus.Succeeded)
			{
				ReleaseInvalidHandle();
				return false;
			}
			for (int i = 0; i < 120; i++)
			{
				if (IsContextReady())
				{
					break;
				}
				await UniTask.Yield();
			}
			return IsContextReady();
		}

		private static bool IsContextReady()
		{
			PPLaserPointerGameContext current = PPLaserPointerGameContext.Current;
			if (current != null)
			{
				return current.IsReady;
			}
			return false;
		}

		public static void Unload()
		{
			if (s_Handle.IsValid())
			{
				AsyncOperationHandle<SceneInstance> asyncOperationHandle = s_Handle;
				s_Handle = default;
				if (asyncOperationHandle.Status != AsyncOperationStatus.Succeeded || !asyncOperationHandle.Result.Scene.isLoaded)
				{
					Addressables.Release(asyncOperationHandle);
				}
				else
				{
					Addressables.UnloadSceneAsync(asyncOperationHandle, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
				}
			}
		}

		private static void ReleaseInvalidHandle()
		{
			if (s_Handle.IsValid())
			{
				Addressables.Release(s_Handle);
			}
			s_Handle = default;
		}

		private static GameObject CreateCover(out CanvasGroup group)
		{
			GameObject gameObject = new GameObject("LaserGameLoadingCover", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster), typeof(Image));
			Canvas component = gameObject.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceOverlay;
			component.sortingOrder = 1000;
			Image component2 = gameObject.GetComponent<Image>();
			component2.color = Color.black;
			component2.raycastTarget = true;
			group = gameObject.GetComponent<CanvasGroup>();
			group.alpha = 0f;
			group.blocksRaycasts = true;
			return gameObject;
		}

		private static async UniTask FadeAsync(CanvasGroup group, float from, float to)
		{
			if (group == null)
			{
				return;
			}
			float t = 0f;
			group.alpha = from;
			while (t < 0.2f)
			{
				await UniTask.Yield();
				if (group == null)
				{
					return;
				}
				t += Time.unscaledDeltaTime;
				group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / 0.2f));
			}
			group.alpha = to;
		}
	}
}
