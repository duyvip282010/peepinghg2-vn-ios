using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PeepingHG2.View
{
	public class PPItemShowcaseView : Singleton<PPItemShowcaseView>
	{
		private class Showing
		{
			public string Id;

			public PPItemShowcase View;

			public AsyncOperationHandle<GameObject> Handle;

			public Tween Fade;
		}

		public const float DefaultFadeDuration = 0.3f;

		[SerializeField]
		private PPItemShowcaseCatalog m_Catalog;

		[SerializeField]
		private RectTransform m_Container;

		[SerializeField]
		[Tooltip("等玩家按關閉時才打開的共用關閉按鈕（根物件要有 Override Sorting Canvas）")]
		private LButton m_CloseButton;

		private Showing m_Current;

		private readonly List<Showing> m_Closing = new List<Showing>();

		private DialogueService_SinglePortrait m_SubscribedService;

		private int m_ShowCount;

		private PPSimpleEvent m_OnClosed;

		private float m_CloseFadeOutDuration;

		public string CurrentId => m_Current?.Id;

		public bool IsWaitingForClose => m_OnClosed != null;

		protected override void Awake()
		{
			base.Awake();
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick += HandleCloseClick;
				m_CloseButton.gameObject.SetActive(value: false);
			}
		}

		public void WaitForClose(float fadeOutDuration, PPSimpleEvent onClosed)
		{
			if (m_Current == null)
			{
				onClosed?.Invoke();
			}
			else if (m_CloseButton == null)
			{
				PPLog.Error("[PPItemShowcaseView] 沒有指定關閉按鈕，無法等玩家關閉，直接推進。");
				onClosed?.Invoke();
			}
			else
			{
				m_OnClosed = onClosed;
				m_CloseFadeOutDuration = fadeOutDuration;
				m_CloseButton.gameObject.SetActive(value: true);
			}
		}

		public void CancelWaitForClose()
		{
			m_OnClosed = null;
			if (m_CloseButton != null)
			{
				m_CloseButton.gameObject.SetActive(value: false);
			}
		}

		private void HandleCloseClick()
		{
			if (IsWaitingForClose)
			{
				Hide(m_CloseFadeOutDuration);
			}
		}

		public void Show(string showcaseId, float fadeInDuration)
		{
			SubscribeDialogueEvents();
			m_ShowCount++;
			Showing showing;
			if (m_Current != null && m_Current.Id == showcaseId)
			{
				FadeTo(m_Current, 1f, fadeInDuration, null);
			}
			else if (TryCreate(showcaseId, out showing))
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

		public void Hide(float fadeOutDuration, PPSimpleEvent onComplete = null)
		{
			PPSimpleEvent onClosed = m_OnClosed;
			CancelWaitForClose();
			if (m_Current == null)
			{
				onComplete?.Invoke();
				onClosed?.Invoke();
				return;
			}
			Showing current = m_Current;
			m_Current = null;
			FadeOutAndDestroy(current, fadeOutDuration, onComplete);
			onClosed?.Invoke();
		}

		public void Clear()
		{
			CancelWaitForClose();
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

		private bool TryCreate(string showcaseId, out Showing showing)
		{
			showing = null;
			if (m_Catalog == null)
			{
				PPLog.Error("[PPItemShowcaseView] 沒有指定 item_showcase_catalog。");
				return false;
			}
			if (!m_Catalog.TryGet(showcaseId, out var entry))
			{
				PPLog.Error("[PPItemShowcaseView] item_showcase_catalog 裡沒有展示 ID「" + showcaseId + "」。");
				return false;
			}
			if (entry.Prefab == null || !entry.Prefab.RuntimeKeyIsValid())
			{
				PPLog.Error("[PPItemShowcaseView] 展示「" + showcaseId + "」沒有指定 prefab，請檢查 item_showcase_catalog。");
				return false;
			}
			AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(entry.Prefab);
			handle.WaitForCompletion();
			if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
			{
				PPLog.Error("[PPItemShowcaseView] 展示「" + showcaseId + "」的 prefab 載入失敗，請確認它已登記成 Addressable、且 Addressables 內容有重建。");
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
				return false;
			}
			GameObject gameObject = Object.Instantiate(handle.Result, m_Container, worldPositionStays: false);
			PPItemShowcase pPItemShowcase = gameObject.GetComponent<PPItemShowcase>();
			if (pPItemShowcase == null)
			{
				PPLog.Warning("[PPItemShowcaseView] 展示「" + showcaseId + "」的 prefab 根物件沒有掛 PPItemShowcase，已自動補上。", gameObject);
				pPItemShowcase = gameObject.AddComponent<PPItemShowcase>();
			}
			showing = new Showing
			{
				Id = showcaseId,
				View = pPItemShowcase,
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
			if (showing.View != null)
			{
				showing.View.IsClosing = true;
			}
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
				PPLog.Warning("[PPItemShowcaseView] 對話「" + dialogueId + "」結束時物品展示「" + showing.Id + "」還開著，已自動關閉。請在對話樹補上「關閉物品展示」節點。");
				Hide(0.3f);
			}
		}

		private void HandleDialogueStop(string dialogueId)
		{
			Clear();
		}

		protected override void OnDestroy()
		{
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick -= HandleCloseClick;
			}
			UnsubscribeDialogueEvents();
			Clear();
			base.OnDestroy();
		}
	}
}
