using System;
using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_Manual : PPPageViewBase, IPPManualThumbnailDelegate
	{
		[SerializeField]
		private PPManualThumbnail _thumbnailPrefab;

		[SerializeField]
		private Transform _thumbnailContainer;

		[Tooltip("掛在項目列容器上的 LToggleGroup；項目鈕生成後登記進來，由它維持單選")]
		[SerializeField]
		private LToggleGroup _thumbnailGroup;

		[SerializeField]
		private PPManualContentDisplayer _displayer;

		[SerializeField]
		private LButton _closeButton;

		[Header("Uncollected Keyword Hint")]
		[Tooltip("目前分頁還有關鍵字沒蒐集就想離開（關閉、切換條目、換頁）時，從上方滑入的提示（container-uncollected-keyword-hint）。留空則只擋下、不顯示提示")]
		[SerializeField]
		private RectTransform _uncollectedKeywordHint;

		private PPSimpleEvent m_OnComplete;

		private List<PPManualThumbnail> _spawnedThumbnails = new List<PPManualThumbnail>();

		private DG.Tweening.Sequence _hintSequence;

		private Vector2 _hintShownPos;

		private bool _isHintPosCaptured;

		private bool _isThumbnailRestorePending;

		private PPManualManager ManualManager => Singleton<PPMainApplication>.Instance.ManualManager;

		protected virtual void Awake()
		{
			if (_displayer != null)
			{
				_displayer.OnLastPageShown += HandleOnLastPageShown;
				_displayer.OnPageLeaveBlocked += ShowUncollectedKeywordHint;
			}
			if (_closeButton != null)
			{
				_closeButton.OnClick += HandleOnCloseClicked;
			}
			if (_thumbnailGroup != null)
			{
				LToggleGroup thumbnailGroup = _thumbnailGroup;
				if (thumbnailGroup.OnSwitchToToggleEvent == null)
				{
					thumbnailGroup.OnSwitchToToggleEvent = new LToggleGroup.SwitchToToggleEvent();
				}
				_thumbnailGroup.OnSwitchToToggleEvent.AddListener(HandleOnThumbnailGroupSwitched);
			}
			if (_uncollectedKeywordHint != null)
			{
				_hintShownPos = _uncollectedKeywordHint.anchoredPosition;
				_isHintPosCaptured = true;
				_uncollectedKeywordHint.gameObject.SetActive(value: false);
			}
		}

		protected override void OnDestroy()
		{
			if (_displayer != null)
			{
				_displayer.OnLastPageShown -= HandleOnLastPageShown;
				_displayer.OnPageLeaveBlocked -= ShowUncollectedKeywordHint;
			}
			if (_closeButton != null)
			{
				_closeButton.OnClick -= HandleOnCloseClicked;
			}
			if (_thumbnailGroup != null && _thumbnailGroup.OnSwitchToToggleEvent != null)
			{
				_thumbnailGroup.OnSwitchToToggleEvent.RemoveListener(HandleOnThumbnailGroupSwitched);
			}
			_hintSequence?.Kill();
			base.OnDestroy();
		}

		public void UpdateView(string focusId = null, int pageIndex = 0, PPSimpleEvent OnComplete = null)
		{
			m_OnComplete = OnComplete;
			if (_thumbnailGroup != null)
			{
				_thumbnailGroup.ClearToggles();
			}
			foreach (PPManualThumbnail spawnedThumbnail in _spawnedThumbnails)
			{
				if (spawnedThumbnail != null)
				{
					UnityEngine.Object.Destroy(spawnedThumbnail.gameObject);
				}
			}
			_spawnedThumbnails.Clear();
			List<PPManualEntryMeta> allUnlockedEntries = ManualManager.GetAllUnlockedEntries();
			if (allUnlockedEntries.Count == 0)
			{
				if (_displayer != null)
				{
					_displayer.Show(null, 0, animated: false);
				}
				return;
			}
			PPManualThumbnail pPManualThumbnail = null;
			foreach (PPManualEntryMeta item in allUnlockedEntries)
			{
				PPManualThumbnail pPManualThumbnail2 = UnityEngine.Object.Instantiate(_thumbnailPrefab, _thumbnailContainer);
				pPManualThumbnail2.Init(item, this);
				_spawnedThumbnails.Add(pPManualThumbnail2);
				if (_thumbnailGroup != null && pPManualThumbnail2.Toggle != null)
				{
					_thumbnailGroup.AddToggle(pPManualThumbnail2.Toggle);
				}
				if (focusId != null && string.Equals(item.Id, focusId, StringComparison.OrdinalIgnoreCase))
				{
					pPManualThumbnail = pPManualThumbnail2;
				}
			}
			RefreshBadges();
			if (pPManualThumbnail != null)
			{
				ShowContent(pPManualThumbnail.Id, pageIndex, animated: false);
			}
			else
			{
				ShowContent(allUnlockedEntries[0].Id, 0, animated: false);
			}
		}

		void IPPManualThumbnailDelegate.OnManualThumbnailClicked(string id)
		{
			if (HasUncollectedKeywordsOnCurrentPage())
			{
				ShowUncollectedKeywordHint();
				_isThumbnailRestorePending = true;
			}
			else
			{
				ShowContent(id, 0, animated: true);
			}
		}

		private void HandleOnThumbnailGroupSwitched(LToggle toggle)
		{
			if (!_isThumbnailRestorePending)
			{
				return;
			}
			_isThumbnailRestorePending = false;
			PPManualEntryMeta pPManualEntryMeta = ((_displayer != null) ? _displayer.CurrentEntry : null);
			if (pPManualEntryMeta == null)
			{
				return;
			}
			foreach (PPManualThumbnail spawnedThumbnail in _spawnedThumbnails)
			{
				if (!(spawnedThumbnail == null) && !(spawnedThumbnail.Toggle == null) && string.Equals(spawnedThumbnail.Id, pPManualEntryMeta.Id, StringComparison.OrdinalIgnoreCase))
				{
					_thumbnailGroup.SwitchToToggle(spawnedThumbnail.Toggle, ignoreSameToggle: true, notifyEvent: false, playAudio: false, instantTransition: true);
					break;
				}
			}
		}

		public override void OnCancel()
		{
			if (HasUncollectedKeywordsOnCurrentPage())
			{
				ShowUncollectedKeywordHint();
				return;
			}
			base.OnCancel();
			PPSimpleEvent onComplete = m_OnComplete;
			m_OnComplete = null;
			onComplete?.Invoke();
		}

		private void HandleOnCloseClicked()
		{
			OnCancel();
		}

		private bool HasUncollectedKeywordsOnCurrentPage()
		{
			if (_displayer != null)
			{
				return _displayer.HasUncollectedKeywordsOnCurrentPage();
			}
			return false;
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

		private void ShowContent(string id, int pageIndex, bool animated)
		{
			PPManualEntryMeta entry = ManualManager.GetEntry(id);
			if (entry == null)
			{
				return;
			}
			if (_displayer != null)
			{
				_displayer.Show(entry, pageIndex, animated);
			}
			foreach (PPManualThumbnail spawnedThumbnail in _spawnedThumbnails)
			{
				if (string.Equals(spawnedThumbnail.Id, id, StringComparison.OrdinalIgnoreCase))
				{
					if (_thumbnailGroup != null && spawnedThumbnail.Toggle != null)
					{
						_thumbnailGroup.SwitchToToggle(spawnedThumbnail.Toggle, ignoreSameToggle: true, notifyEvent: false, playAudio: false, instantTransition: true);
					}
					m_FirstFocusWhenInteractable = spawnedThumbnail.gameObject;
					break;
				}
			}
		}

		private void HandleOnLastPageShown(PPManualEntryMeta entry)
		{
			if (entry != null && !ManualManager.IsRead(entry.Id))
			{
				ManualManager.MarkRead(entry.Id);
				RefreshBadges();
			}
		}

		private void RefreshBadges()
		{
			foreach (PPManualThumbnail spawnedThumbnail in _spawnedThumbnails)
			{
				spawnedThumbnail.SetBadge(ManualManager.HasUnread(spawnedThumbnail.Id));
			}
		}
	}
}
