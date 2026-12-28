using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.DialogueSystem.SinglePortrait;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public class PPComicView : Singleton<PPComicView>
	{
		private class Showing
		{
			public string Id;

			public PPComicPage View;

			public AsyncOperationHandle<GameObject> Handle;

			public Tween Fade;
		}

		public const float DefaultFadeDuration = 0.3f;

		[SerializeField]
		private PPComicCatalog m_Catalog;

		[SerializeField]
		private RectTransform m_Container;

		private Showing m_Current;

		private readonly List<Showing> m_Closing = new List<Showing>();

		private DialogueService_SinglePortrait m_SubscribedService;

		private int m_ShowCount;

		public string CurrentId => m_Current?.Id;

		public void Show(string comicId, float fadeInDuration)
		{
			SubscribeDialogueEvents();
			m_ShowCount++;
			Showing showing;
			if (m_Current != null && m_Current.Id == comicId)
			{
				FadeTo(m_Current, 1f, fadeInDuration, null);
			}
			else if (TryCreate(comicId, out showing))
			{
				if (m_Current != null)
				{
					FadeOutAndDestroy(m_Current, fadeInDuration, null);
				}
				m_Current = showing;
				showing.View.CanvasGroup.alpha = 0f;
				FadeTo(showing, 1f, fadeInDuration, null);
			}
		}

		public float PlayPanel(string comicId, string panelId, bool closeOthers = false)
		{
			if (!CheckCurrent(comicId, "播放分鏡格「" + panelId + "」"))
			{
				return -1f;
			}
			if (!m_Current.View.TryGetPanel(panelId, out var panel))
			{
				PPLog.Error("[PPComicView] 漫畫「" + m_Current.Id + "」裡沒有分鏡格「" + panelId + "」（格子 ID 就是物件名稱，改名要回頭改節點）。");
				return -1f;
			}
			if (closeOthers)
			{
				m_Current.View.CloseAllPanels(panel);
			}
			return panel.Play();
		}

		public void CloseAllPanels(string comicId)
		{
			if (CheckCurrent(comicId, "關掉分鏡格"))
			{
				m_Current.View.CloseAllPanels();
			}
		}

		private bool CheckCurrent(string comicId, string action)
		{
			if (m_Current == null)
			{
				PPLog.Error("[PPComicView] " + action + "失敗：目前沒有顯示中的漫畫頁，請先接「顯示漫畫頁」節點。");
				return false;
			}
			if (!string.IsNullOrEmpty(comicId) && m_Current.Id != comicId)
			{
				PPLog.Error("[PPComicView] " + action + "失敗：節點指定漫畫「" + comicId + "」，但目前顯示的是「" + m_Current.Id + "」。");
				return false;
			}
			return true;
		}

		public void Hide(float fadeOutDuration, PPSimpleEvent onComplete = null)
		{
			if (m_Current == null)
			{
				onComplete?.Invoke();
				return;
			}
			Showing current = m_Current;
			m_Current = null;
			FadeOutAndDestroy(current, fadeOutDuration, onComplete);
		}

		public void Clear()
		{
			if (m_Current != null)
			{
				DestroyShowing(m_Current);
				m_Current = null;
			}
			foreach (Showing item in m_Closing)
			{
				DestroyShowing(item);
			}
			m_Closing.Clear();
		}

		private bool TryCreate(string comicId, out Showing showing)
		{
			showing = null;
			if (m_Catalog == null)
			{
				PPLog.Error("[PPComicView] 沒有指定 comic_catalog。");
				return false;
			}
			if (!m_Catalog.TryGet(comicId, out var entry))
			{
				PPLog.Error("[PPComicView] comic_catalog 裡沒有漫畫 ID「" + comicId + "」。");
				return false;
			}
			if (entry.Prefab == null || !entry.Prefab.RuntimeKeyIsValid())
			{
				PPLog.Error("[PPComicView] 漫畫「" + comicId + "」沒有指定 prefab，請檢查 comic_catalog。");
				return false;
			}
			AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(entry.Prefab);
			handle.WaitForCompletion();
			if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
			{
				PPLog.Error("[PPComicView] 漫畫「" + comicId + "」的 prefab 載入失敗，請確認它已登記成 Addressable、且 Addressables 內容有重建。");
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
				return false;
			}
			GameObject gameObject = Object.Instantiate(handle.Result, m_Container, worldPositionStays: false);
			PPComicPage pPComicPage = gameObject.GetComponent<PPComicPage>();
			if (pPComicPage == null)
			{
				PPLog.Warning("[PPComicView] 漫畫「" + comicId + "」的 prefab 根物件沒有掛 PPComicPage，已自動補上。", gameObject);
				pPComicPage = gameObject.AddComponent<PPComicPage>();
			}
			showing = new Showing
			{
				Id = comicId,
				View = pPComicPage,
				Handle = handle
			};
			return true;
		}

		private void FadeTo(Showing showing, float alpha, float duration, TweenCallback onComplete)
		{
			showing.Fade?.Kill();
			showing.Fade = showing.View.CanvasGroup.DOFade(alpha, Mathf.Max(0f, duration)).SetLink(showing.View.gameObject).OnComplete(onComplete);
		}

		private void FadeOutAndDestroy(Showing showing, float duration, PPSimpleEvent onComplete)
		{
			m_Closing.Add(showing);
			FadeTo(showing, 0f, duration, () =>
			{
				m_Closing.Remove(showing);
				DestroyShowing(showing);
				onComplete?.Invoke();
			});
		}

		private void DestroyShowing(Showing showing)
		{
			showing.Fade?.Kill();
			showing.Fade = null;
			if (showing.View != null)
			{
				Object.Destroy(showing.View.gameObject);
			}
			showing.View = null;
			if (showing.Handle.IsValid())
			{
				ReleaseNextFrame(showing.Handle).Forget();
			}
			showing.Handle = default;
		}

		private static async UniTaskVoid ReleaseNextFrame(AsyncOperationHandle<GameObject> handle)
		{
			await UniTask.NextFrame();
			if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}

		private void SubscribeDialogueEvents()
		{
			if (m_SubscribedService == null && !(Singleton<PPCoreApplication>.Instance == null) && Singleton<PPCoreApplication>.Instance.DialogueService != null)
			{
				m_SubscribedService = Singleton<PPCoreApplication>.Instance.DialogueService;
				m_SubscribedService.OnDialogueEnd += HandleDialogueEnd;
				m_SubscribedService.OnDialogueStop += HandleDialogueStop;
			}
		}

		private void UnsubscribeDialogueEvents()
		{
			if (m_SubscribedService != null)
			{
				m_SubscribedService.OnDialogueEnd -= HandleDialogueEnd;
				m_SubscribedService.OnDialogueStop -= HandleDialogueStop;
				m_SubscribedService = null;
			}
		}

		private void HandleDialogueEnd(string dialogueId)
		{
			if (m_Current != null)
			{
				CloseLeftoverNextFrame(dialogueId, m_Current, m_ShowCount).Forget();
			}
		}

		private async UniTaskVoid CloseLeftoverNextFrame(string dialogueId, Showing showing, int showCount)
		{
			await UniTask.NextFrame();
			if (!(this == null) && m_Current == showing && m_ShowCount == showCount)
			{
				PPLog.Warning("[PPComicView] 對話「" + dialogueId + "」結束時漫畫「" + showing.Id + "」還開著，已自動關閉。請在對話樹補上「關閉漫畫頁」節點。");
				Hide(0.3f);
			}
		}

		private void HandleDialogueStop(string dialogueId)
		{
			Clear();
		}

		protected override void OnDestroy()
		{
			UnsubscribeDialogueEvents();
			Clear();
			base.OnDestroy();
		}
	}
}
