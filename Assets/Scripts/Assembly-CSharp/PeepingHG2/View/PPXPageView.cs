using System;
using System.Collections.Generic;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPXPageView : PPBaseWebpageView, IPPXPostViewDelegate
	{
		[Header("Page Settings")]
		[SerializeField]
		private DialogueActorId _targetActorId;

		[Header("Personal Profile References")]
		[SerializeField]
		private Image _avatar;

		[SerializeField]
		private LocalizeStringEvent _displayName;

		[SerializeField]
		private LocalizeStringEvent _displayName_Minor;

		[SerializeField]
		private LocalizeStringEvent _threads;

		[SerializeField]
		private LocalizeStringEvent _bioText;

		[SerializeField]
		private TextMeshProUGUI _xIdText;

		[SerializeField]
		private LocalizeStringEvent _joinDateText;

		[SerializeField]
		private LocalizeStringEvent _followingCountText;

		[SerializeField]
		private LocalizeStringEvent _followerCountText;

		[Header("UI References")]
		[SerializeField]
		private Transform _postContainer;

		[SerializeField]
		private RectTransform _uncollectedKeywordHint;

		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private LButton _followBtn;

		[SerializeField]
		private LButton _followCancelBtn;

		[Header("Most Visited Section")]
		[SerializeField]
		private GameObject _mostVisitedContainer;

		[SerializeField]
		private Image _mostVisitedAvatar;

		[SerializeField]
		private LocalizeStringEvent _mostVisitedDisplayName;

		[SerializeField]
		private TextMeshProUGUI _mostVisitedXId;

		[SerializeField]
		private LocalizeStringEvent _mostVisitedFollowerCount;

		[Header("Prefabs")]
		[SerializeField]
		private PPXPostView _postPrefab;

		[Header("Open Fade")]
		[Tooltip("開頁淡入用的 CanvasGroup。留空就用上面 UI Layer 的 _canvasGroup（根物件）。指定子節點的 CanvasGroup 時，淡入只會蓋到那顆子樹，子樹外的東西（背景、關閉鈕）不會跟著淡；而且子樹裡不能再有勾 Ignore Parent Groups 的 CanvasGroup，否則會穿幫。")]
		[SerializeField]
		private CanvasGroup _fadeCanvasGroup;

		private List<PPXPostView> _activePosts = new List<PPXPostView>();

		private PPXManager _manager;

		private PPCharacterSettingManager _charSettingManager;

		private string _currentCharacterId;

		private DG.Tweening.Sequence _hintSequence;

		private Vector2 _hintShownPos;

		private bool _isHintPosCaptured;

		private const int _openSettleFrames = 2;

		private const float _openFadeDuration = 0.15f;

		private const float _openMaxWaitSeconds = 1f;

		private CanvasGroup FadeCanvasGroup
		{
			get
			{
				if (!(_fadeCanvasGroup != null))
				{
					return _canvasGroup;
				}
				return _fadeCanvasGroup;
			}
		}

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_manager = Singleton<PPMainApplication>.Instance.XManager;
			_charSettingManager = Singleton<PPMainApplication>.Instance.CharacterSettingManager;
			if (_uncollectedKeywordHint != null)
			{
				_hintShownPos = _uncollectedKeywordHint.anchoredPosition;
				_isHintPosCaptured = true;
				_uncollectedKeywordHint.gameObject.SetActive(value: false);
			}
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			CanvasGroup fadeCanvasGroup = FadeCanvasGroup;
			if (!(fadeCanvasGroup == null))
			{
				fadeCanvasGroup.alpha = 0f;
				ShowContentDelayed(fadeCanvasGroup).Forget();
			}
		}

		private async UniTaskVoid ShowContentDelayed(CanvasGroup fadeGroup)
		{
			CancellationToken token = this.GetCancellationTokenOnDestroy();
			await UniTask.Yield(PlayerLoopTiming.Update, token);
			await WaitForLocalizedStrings(token);
			await UniTask.DelayFrame(2, PlayerLoopTiming.Update, token);
			fadeGroup.DOFade(1f, 0.15f).SetLink(gameObject);
		}

		private async UniTask WaitForLocalizedStrings(CancellationToken token)
		{
			LocalizeStringEvent[] stringEvents = GetComponentsInChildren<LocalizeStringEvent>(includeInactive: false);
			float deadline = Time.unscaledTime + 1f;
			while (Time.unscaledTime < deadline)
			{
				bool flag = true;
				LocalizeStringEvent[] array = stringEvents;
				foreach (LocalizeStringEvent localizeStringEvent in array)
				{
					if (localizeStringEvent == null || !localizeStringEvent.isActiveAndEnabled)
					{
						continue;
					}
					LocalizedString stringReference = localizeStringEvent.StringReference;
					if (stringReference != null && !stringReference.IsEmpty)
					{
						AsyncOperationHandle<LocalizedDatabase<UnityEngine.Localization.Tables.StringTable, UnityEngine.Localization.Tables.StringTableEntry>.TableEntryResult> currentLoadingOperationHandle = stringReference.CurrentLoadingOperationHandle;
						if (currentLoadingOperationHandle.IsValid() && !currentLoadingOperationHandle.IsDone)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}
		}

		public override void UpdateView()
		{
			_currentCharacterId = _targetActorId.Id;
			RenderTimeline();
			UpdateHeader();
		}

		private void RenderTimeline()
		{
			if (_manager == null)
			{
				return;
			}
			PPXCharacterTimelineModel timeline = _manager.GetTimeline(_currentCharacterId);
			ClearTimeline();
			if (timeline == null)
			{
				return;
			}
			foreach (PPXPostThreadModel unlockedThread in timeline.UnlockedThreads)
			{
				if (unlockedThread.OriginalPost != null)
				{
					PPXPostView pPXPostView = UnityEngine.Object.Instantiate(_postPrefab, _postContainer);
					pPXPostView.Initialize(unlockedThread.OriginalPost, _manager, this);
					_activePosts.Add(pPXPostView);
				}
			}
		}

		private void UpdateHeader()
		{
			if (_manager != null)
			{
				PPXCharacterTimelineModel timeline = _manager.GetTimeline(_currentCharacterId);
				if (timeline != null && timeline.Profile != null)
				{
					PPXCharacterProfileModel profile = timeline.Profile;
					_avatar.sprite = _charSettingManager.GetXPortrait(_currentCharacterId);
					_displayName.StringReference = profile.DisplayName;
					_displayName_Minor.StringReference = profile.DisplayName;
					_bioText.StringReference = profile.Bio;
					_xIdText.text = "@" + profile.XId;
					_threads.StringReference.Arguments = new object[1] { timeline.Threads.Count };
					_joinDateText.StringReference.Arguments = new object[2] { profile.JoinYear, profile.JoinMonth };
					_followingCountText.StringReference.Arguments = new object[1] { profile.FollowingCount };
					int num = profile.FollowerCount + (profile.IsFollowedByPlayer ? 1 : 0);
					_followerCountText.StringReference.Arguments = new object[1] { num };
					_followerCountText.RefreshString();
					UpdateFollowButtonState(profile);
					UpdateMostVisitedSection(profile);
				}
			}
		}

		private void UpdateFollowButtonState(PPXCharacterProfileModel profile)
		{
			_followBtn.gameObject.SetActive(!profile.IsFollowedByPlayer);
			_followCancelBtn.gameObject.SetActive(profile.IsFollowedByPlayer);
			_followBtn.SetOnClickAction(() =>
			{
				HandleOnFollowClick(profile);
			});
			_followCancelBtn.SetOnClickAction(() =>
			{
				HandleOnFollowCancelClick(profile);
			});
		}

		private void HandleOnFollowClick(PPXCharacterProfileModel profile)
		{
			_manager.SetFollowStatus(profile, isFollowed: true);
			_followBtn.gameObject.SetActive(value: true);
			_followCancelBtn.gameObject.SetActive(value: false);
			UpdateHeader();
		}

		private void HandleOnFollowCancelClick(PPXCharacterProfileModel profile)
		{
			_manager.SetFollowStatus(profile, isFollowed: false);
			_followBtn.gameObject.SetActive(value: false);
			_followCancelBtn.gameObject.SetActive(value: true);
			UpdateHeader();
		}

		private void UpdateMostVisitedSection(PPXCharacterProfileModel profile)
		{
			_mostVisitedContainer.SetActive(value: false);
			if (!string.IsNullOrEmpty(profile.MostVisitedCharacterId))
			{
				PPXCharacterProfileModel profile2 = _manager.GetProfile(profile.MostVisitedCharacterId);
				if (profile2 != null)
				{
					_mostVisitedContainer.SetActive(value: true);
					_mostVisitedAvatar.sprite = _charSettingManager.GetXPortrait(profile.MostVisitedCharacterId);
					_mostVisitedDisplayName.StringReference = profile2.DisplayName;
					_mostVisitedXId.text = "@" + profile2.XId;
					_mostVisitedFollowerCount.StringReference.Arguments = new object[1] { profile2.FollowerCount };
				}
			}
		}

		private void ClearTimeline()
		{
			foreach (PPXPostView activePost in _activePosts)
			{
				if (activePost != null)
				{
					UnityEngine.Object.Destroy(activePost.gameObject);
				}
			}
			_activePosts.Clear();
		}

		public override void OnCancel()
		{
			if (HasUncollectedKeywords())
			{
				ShowUncollectedKeywordHint();
			}
			else
			{
				base.OnCancel();
			}
		}

		private void ShowUncollectedKeywordHint()
		{
			if (!(_uncollectedKeywordHint == null))
			{
				if (!_isHintPosCaptured)
				{
					_hintShownPos = _uncollectedKeywordHint.anchoredPosition;
					_isHintPosCaptured = true;
				}
				_hintSequence?.Kill();
				_uncollectedKeywordHint.gameObject.SetActive(value: true);
				float y = _uncollectedKeywordHint.rect.height + 100f;
				Vector2 vector = _hintShownPos + new Vector2(0f, y);
				_uncollectedKeywordHint.anchoredPosition = vector;
				_hintSequence = DOTween.Sequence();
				_hintSequence.Append(_uncollectedKeywordHint.DOAnchorPos(_hintShownPos, 0.5f).SetEase(Ease.OutBack));
				_hintSequence.AppendInterval(3f);
				_hintSequence.Append(_uncollectedKeywordHint.DOAnchorPos(vector, 0.5f).SetEase(Ease.InBack));
				_hintSequence.OnComplete(() =>
				{
					_uncollectedKeywordHint.gameObject.SetActive(value: false);
				});
				_hintSequence.SetLink(gameObject);
			}
		}

		private bool HasUncollectedKeywords()
		{
			foreach (PPXPostView activePost in _activePosts)
			{
				if (activePost != null && activePost.HasUncollectedKeywordsRecursive())
				{
					return true;
				}
			}
			return false;
		}

		void IPPXPostViewDelegate.OnReplyClick()
		{
		}

		private async UniTask ScrollToBottom()
		{
			if (!(_scrollRect == null))
			{
				await UniTask.Delay(TimeSpan.FromMilliseconds(50.0));
				await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
				await _scrollRect.DOVerticalNormalizedPos(0f, 0.2f).SetEase(Ease.OutCubic).ToUniTask();
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_hintSequence?.Kill();
		}
	}
}
