using System;
using Cysharp.Threading.Tasks;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPOpeningCinematicLoader : MonoBehaviour
	{
		[Tooltip("開場動畫 prefab（根物件掛 PPOpeningCinematicView），必須登記在 Addressables 的 OpeningCinematic 群組")]
		[SerializeField]
		private AssetReferenceGameObject m_Prefab;

		[Tooltip("載入期間黑幕的 Canvas sorting order，要蓋過場景所有 UI；動畫 prefab 自己的 Canvas 是 100")]
		[SerializeField]
		private int m_CoverSortingOrder = 100;

		private AsyncOperationHandle<GameObject> m_Handle;

		private GameObject m_Instance;

		private GameObject m_Cover;

		private bool m_IsPlaying;

		private static bool s_PreloadRequested;

		public static void RequestPreload()
		{
			s_PreloadRequested = true;
		}

		private void Start()
		{
			if (s_PreloadRequested)
			{
				s_PreloadRequested = false;
				StartLoad();
			}
		}

		private void StartLoad()
		{
			if (!m_Handle.IsValid() && m_Prefab != null && m_Prefab.RuntimeKeyIsValid())
			{
				m_Handle = Addressables.LoadAssetAsync<GameObject>(m_Prefab);
			}
		}

		public void Dismiss()
		{
			if (!m_IsPlaying)
			{
				HideCover();
				ReleaseHandle();
			}
		}

		public void Play(PPSimpleEvent onComplete)
		{
			if (!m_IsPlaying)
			{
				m_IsPlaying = true;
				PlayAsync(onComplete).Forget();
			}
		}

		private async UniTaskVoid PlayAsync(PPSimpleEvent onComplete)
		{
			Debug.Log("[PPOpeningCinematicLoader] show_cover");
			ShowCover();
			if (m_Prefab == null || !m_Prefab.RuntimeKeyIsValid())
			{
				PPLog.Error("[PPOpeningCinematicLoader] 沒有指定開場動畫 prefab，直接跳過開場動畫");
				Finish(onComplete);
				return;
			}
			s_PreloadRequested = false;
			Debug.Log("[PPOpeningCinematicLoader] load_start guid=" + m_Prefab.AssetGUID);
			StartLoad();
			try
			{
				await m_Handle;
			}
			catch (Exception ex)
			{
				PPLog.Error("[PPOpeningCinematicLoader] 開場動畫 prefab 載入拋出例外：" + ex.Message);
			}
			if (this == null)
			{
				return;
			}
			if (m_Handle.Status != AsyncOperationStatus.Succeeded || m_Handle.Result == null)
			{
				PPLog.Error("[PPOpeningCinematicLoader] 開場動畫 prefab 載入失敗，請確認它已登記在 Addressables 的 OpeningCinematic 群組、且內容有重建；直接跳過開場動畫");
				Finish(onComplete);
				return;
			}
			Debug.Log("[PPOpeningCinematicLoader] load_ok instantiating");
			PPOpeningCinematicView component = null;
			try
			{
				m_Instance = UnityEngine.Object.Instantiate(m_Handle.Result);
				component = m_Instance.GetComponent<PPOpeningCinematicView>();
			}
			catch (Exception ex)
			{
				PPLog.Error("[PPOpeningCinematicLoader] instantiate exception: " + ex.Message);
				Finish(onComplete);
				return;
			}
			if (component == null)
			{
				PPLog.Error("[PPOpeningCinematicLoader] 開場動畫 prefab 根物件上沒有 PPOpeningCinematicView，直接跳過開場動畫");
				Finish(onComplete);
				return;
			}
			Debug.Log("[PPOpeningCinematicLoader] play_start");
			try
			{
				component.Play(() =>
				{
					Debug.Log("[PPOpeningCinematicLoader] play_complete");
					Finish(onComplete);
				});
			}
			catch (Exception ex)
			{
				PPLog.Error("[PPOpeningCinematicLoader] component.Play exception: " + ex.Message);
				Finish(onComplete);
				return;
			}
			HideCover();
		}

		private void Finish(PPSimpleEvent onComplete)
		{
			HideCover();
			if (m_Instance != null)
			{
				UnityEngine.Object.Destroy(m_Instance);
				m_Instance = null;
			}
			ReleaseHandle();
			m_IsPlaying = false;
			onComplete?.Invoke();
		}

		private void ReleaseHandle()
		{
			if (m_Handle.IsValid())
			{
				AsyncOperationHandle<GameObject> handle = m_Handle;
				m_Handle = default;
				ReleaseNextFrame(handle).Forget();
			}
		}

		private static async UniTaskVoid ReleaseNextFrame(AsyncOperationHandle<GameObject> handle)
		{
			await UniTask.NextFrame();
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}

		private void ShowCover()
		{
			if (m_Cover != null)
			{
				m_Cover.SetActive(value: true);
				return;
			}
			m_Cover = new GameObject("OpeningCinematicCover", typeof(RectTransform), typeof(Canvas), typeof(Image));
			m_Cover.transform.SetParent(transform, worldPositionStays: false);
			Canvas component = m_Cover.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceOverlay;
			component.sortingOrder = m_CoverSortingOrder;
			Image component2 = m_Cover.GetComponent<Image>();
			component2.color = Color.black;
			component2.raycastTarget = true;
		}

		private void HideCover()
		{
			if (m_Cover != null)
			{
				m_Cover.SetActive(value: false);
			}
		}

		private void OnDestroy()
		{
			if (m_Instance != null)
			{
				UnityEngine.Object.Destroy(m_Instance);
			}
			ReleaseHandle();
		}
	}
}
