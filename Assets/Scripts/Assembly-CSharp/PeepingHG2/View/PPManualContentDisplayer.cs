using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPManualContentDisplayer : MonoBehaviour
	{
		[Serializable]
		private class PagePrefabEntry
		{
			[SerializeField]
			private string _key;

			[SerializeField]
			private GameObject _prefab;

			public string Key => _key;

			public GameObject Prefab => _prefab;
		}

		[Header("Page prefabs（說明圖：每分頁一個 prefab，key＝Sheet 的 id_sprite）")]
		[Tooltip("prefab 實例的父物件。層級順序在 prefab 裡排好：必須排在左右翻頁區之前，程式不會在 runtime 調 sibling 順序")]
		[SerializeField]
		private RectTransform _pagePrefabRoot;

		[SerializeField]
		private List<PagePrefabEntry> _pagePrefabs = new List<PagePrefabEntry>();

		[SerializeField]
		private LocalizeStringEvent _descriptionLoc;

		[Tooltip("標題列副標題：顯示目前條目的標題（沿用 CaptionKey，語言切換即時更新）。在 container-Content 底下，跟其他內容一樣等遮住才換")]
		[SerializeField]
		private LocalizeStringEvent _subtitleLoc;

		[SerializeField]
		private LButton _prevButton;

		[SerializeField]
		private LButton _nextButton;

		[Tooltip("右下角的 Next Page 大按鈕（含 Next Page 藥丸圖與折角）。功能同 _nextButton；沒有下一頁時整顆隱藏")]
		[SerializeField]
		private LButton _nextPageButton;

		[Header("Click-to-page zones（說明圖／說明文字左右半邊，點擊即翻頁）")]
		[SerializeField]
		private LButton _imagePrevZone;

		[SerializeField]
		private LButton _imageNextZone;

		[SerializeField]
		private LButton _textPrevZone;

		[SerializeField]
		private LButton _textNextZone;

		[Header("Page Indicators")]
		[SerializeField]
		private PPManualPageIndicator _indicatorPrefab;

		[SerializeField]
		private Transform _indicatorContainer;

		[Tooltip("掛在指示器容器上的 LToggleGroup；指示器池化且依頁碼順序生成，群組 index 即頁碼 index")]
		[SerializeField]
		private LToggleGroup _indicatorGroup;

		[Header("Page-turn animation")]
		[Tooltip("翻頁動畫（掛在 ImagePage）。留空則內容立即更新")]
		[SerializeField]
		private PPManualPageTurnAnimation _pageTurn;

		private static readonly Regex _linkIdRegex = new Regex("<link=\"?([^\">]+)\"?>", RegexOptions.Compiled);

		private bool _isIndicatorRestorePending;

		private PPManualEntryMeta _currentEntry;

		private int _currentPageIndex;

		private List<PPManualPageIndicator> _spawnedIndicators = new List<PPManualPageIndicator>();

		private Dictionary<string, GameObject> _pagePrefabLookup = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

		private Dictionary<string, GameObject> _pageInstances = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

		private GameObject _activePageInstance;

		private bool _hasPendingApply;

		public PPManualEntryMeta CurrentEntry => _currentEntry;

		public int CurrentPageIndex => _currentPageIndex;

		public event Action<PPManualEntryMeta> OnLastPageShown;

		public event Action OnPageLeaveBlocked;

		private void Awake()
		{
			foreach (PagePrefabEntry pagePrefab in _pagePrefabs)
			{
				if (pagePrefab != null && !string.IsNullOrWhiteSpace(pagePrefab.Key) && !(pagePrefab.Prefab == null))
				{
					string text = pagePrefab.Key.Trim();
					if (_pagePrefabLookup.ContainsKey(text))
					{
						PPLog.Warning("[PPManualContentDisplayer] 說明圖 prefab key 重複：" + text + "，以第一筆為準");
					}
					else
					{
						_pagePrefabLookup.Add(text, pagePrefab.Prefab);
					}
				}
			}
			if ((bool)_imagePrevZone)
			{
				_imagePrevZone.OnClick += HandleOnPrevPageClicked;
			}
			if ((bool)_imageNextZone)
			{
				_imageNextZone.OnClick += HandleOnNextPageClicked;
			}
			if ((bool)_textPrevZone)
			{
				_textPrevZone.OnClick += HandleOnPrevPageClicked;
			}
			if ((bool)_textNextZone)
			{
				_textNextZone.OnClick += HandleOnNextPageClicked;
			}
			if ((bool)_nextPageButton)
			{
				_nextPageButton.OnClick += HandleOnNextPageClicked;
			}
			if ((bool)_pageTurn)
			{
				_pageTurn.OnContentHidden += HandleOnContentHidden;
			}
			if ((bool)_indicatorGroup)
			{
				LToggleGroup indicatorGroup = _indicatorGroup;
				if (indicatorGroup.OnSwitchToToggleEvent == null)
				{
					indicatorGroup.OnSwitchToToggleEvent = new LToggleGroup.SwitchToToggleEvent();
				}
				_indicatorGroup.OnSwitchToToggleEvent.AddListener(HandleOnIndicatorGroupSwitched);
			}
		}

		private void OnDestroy()
		{
			if ((bool)_indicatorGroup && _indicatorGroup.OnSwitchToToggleEvent != null)
			{
				_indicatorGroup.OnSwitchToToggleEvent.RemoveListener(HandleOnIndicatorGroupSwitched);
			}
			if ((bool)_pageTurn)
			{
				_pageTurn.OnContentHidden -= HandleOnContentHidden;
			}
			foreach (PPManualPageIndicator spawnedIndicator in _spawnedIndicators)
			{
				if (spawnedIndicator != null)
				{
					spawnedIndicator.OnSelectedByUser -= HandleOnIndicatorSelected;
				}
			}
			if ((bool)_nextPageButton)
			{
				_nextPageButton.OnClick -= HandleOnNextPageClicked;
			}
			if ((bool)_imagePrevZone)
			{
				_imagePrevZone.OnClick -= HandleOnPrevPageClicked;
			}
			if ((bool)_imageNextZone)
			{
				_imageNextZone.OnClick -= HandleOnNextPageClicked;
			}
			if ((bool)_textPrevZone)
			{
				_textPrevZone.OnClick -= HandleOnPrevPageClicked;
			}
			if ((bool)_textNextZone)
			{
				_textNextZone.OnClick -= HandleOnNextPageClicked;
			}
		}

		public void Show(PPManualEntryMeta entry, int pageIndex = 0, bool animated = true)
		{
			_currentEntry = entry;
			int num = ((entry != null && entry.Pages != null) ? entry.Pages.Count : 0);
			_currentPageIndex = ((num > 0) ? Mathf.Clamp(pageIndex, 0, num - 1) : 0);
			if (animated)
			{
				RequestRefresh();
			}
			else
			{
				ApplyImmediately();
			}
		}

		public void HandleOnPrevPageClicked()
		{
			if (_currentEntry != null && _currentPageIndex > 0 && !IsPageLeaveBlocked())
			{
				_currentPageIndex--;
				RequestRefresh();
			}
		}

		public void HandleOnNextPageClicked()
		{
			if (_currentEntry != null && _currentPageIndex < _currentEntry.Pages.Count - 1 && !IsPageLeaveBlocked())
			{
				_currentPageIndex++;
				RequestRefresh();
			}
		}

		public bool JumpToPage(int pageIndex)
		{
			if (_currentEntry == null)
			{
				return true;
			}
			if (pageIndex < 0 || pageIndex >= _currentEntry.Pages.Count)
			{
				return true;
			}
			if (pageIndex == _currentPageIndex)
			{
				return true;
			}
			if (IsPageLeaveBlocked())
			{
				return false;
			}
			_currentPageIndex = pageIndex;
			RequestRefresh();
			return true;
		}

		private void HandleOnIndicatorSelected(PPManualPageIndicator indicator)
		{
			if (!(indicator == null) && !JumpToPage(indicator.PageIndex))
			{
				_isIndicatorRestorePending = true;
			}
		}

		private void HandleOnIndicatorGroupSwitched(LToggle toggle)
		{
			if (_isIndicatorRestorePending)
			{
				_isIndicatorRestorePending = false;
				_indicatorGroup.SwitchToToggle(_currentPageIndex, ignoreSameToggle: true, notifyEvent: false, playAudio: false, instantTransition: true);
			}
		}

		public bool HasUncollectedKeywordsOnCurrentPage()
		{
			if (_currentEntry == null || _currentEntry.Pages == null)
			{
				return false;
			}
			if (_currentPageIndex < 0 || _currentPageIndex >= _currentEntry.Pages.Count)
			{
				return false;
			}
			PPManualPageMeta pPManualPageMeta = _currentEntry.Pages[_currentPageIndex];
			if (pPManualPageMeta == null || string.IsNullOrEmpty(pPManualPageMeta.ContentKey))
			{
				return false;
			}
			string uILocalizedText = PPExtension.GetUILocalizedText(pPManualPageMeta.ContentKey);
			if (string.IsNullOrEmpty(uILocalizedText))
			{
				return false;
			}
			PPKeywordManager keywordManager = Singleton<PPMainApplication>.Instance.KeywordManager;
			foreach (Match item in _linkIdRegex.Matches(uILocalizedText))
			{
				string[] array = KeywordCollectUtil.SplitKeywordIds(item.Groups[1].Value);
				foreach (string keyword in array)
				{
					if (!keywordManager.HasCompletedKeyId(keyword))
					{
						return true;
					}
				}
			}
			return false;
		}

		private bool IsPageLeaveBlocked()
		{
			if (!HasUncollectedKeywordsOnCurrentPage())
			{
				return false;
			}
			OnPageLeaveBlocked?.Invoke();
			return true;
		}

		private void RequestRefresh()
		{
			if (_pageTurn == null || !_pageTurn.isActiveAndEnabled)
			{
				ApplyImmediately();
				return;
			}
			_hasPendingApply = true;
			if (!_pageTurn.IsPlaying || _pageTurn.HasHiddenFired)
			{
				_pageTurn.Play();
			}
		}

		private void ApplyImmediately()
		{
			_hasPendingApply = false;
			ApplyDisplay();
		}

		private void HandleOnContentHidden()
		{
			if (_hasPendingApply)
			{
				_hasPendingApply = false;
				ApplyDisplay();
			}
		}

		private void ApplyDisplay()
		{
			if (_currentEntry == null || _currentEntry.Pages.Count == 0)
			{
				ShowPagePrefab(null);
				if ((bool)_descriptionLoc)
				{
					_descriptionLoc.gameObject.SetActive(value: false);
				}
				if ((bool)_subtitleLoc)
				{
					_subtitleLoc.gameObject.SetActive(_currentEntry != null);
				}
				if ((bool)_subtitleLoc && _currentEntry != null)
				{
					_subtitleLoc.StringReference = PPExtension.GetUILocalizedString(_currentEntry.CaptionKey);
					_subtitleLoc.RefreshString();
				}
				UpdateButtons();
				UpdateIndicators();
				return;
			}
			PPManualPageMeta pPManualPageMeta = _currentEntry.Pages[_currentPageIndex];
			if ((bool)_subtitleLoc)
			{
				_subtitleLoc.gameObject.SetActive(value: true);
				_subtitleLoc.StringReference = PPExtension.GetUILocalizedString(_currentEntry.CaptionKey);
				_subtitleLoc.RefreshString();
			}
			ShowPagePrefab(pPManualPageMeta.SpriteId);
			if (_descriptionLoc != null)
			{
				_descriptionLoc.StringReference = PPExtension.GetUILocalizedString(pPManualPageMeta.ContentKey);
				_descriptionLoc.gameObject.SetActive(value: true);
			}
			UpdateButtons();
			UpdateIndicators();
			if (_currentPageIndex == _currentEntry.Pages.Count - 1)
			{
				OnLastPageShown?.Invoke(_currentEntry);
			}
		}

		private void ShowPagePrefab(string key)
		{
			if (_activePageInstance != null)
			{
				_activePageInstance.SetActive(value: false);
				_activePageInstance = null;
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				if (_currentEntry != null)
				{
					PPLog.Warning($"[PPManualContentDisplayer] 條目 {_currentEntry.Id} 第 {_currentPageIndex + 1} 頁的 id_sprite 未填，說明圖不顯示");
				}
				return;
			}
			key = key.Trim();
			if (!_pageInstances.TryGetValue(key, out var value))
			{
				if (_pagePrefabRoot == null)
				{
					PPLog.Warning("[PPManualContentDisplayer] _pagePrefabRoot 未指定，說明圖不顯示");
					return;
				}
				if (!_pagePrefabLookup.TryGetValue(key, out var value2))
				{
					PPLog.Warning("[PPManualContentDisplayer] 找不到說明圖 prefab：id_sprite = " + key + "（條目 " + _currentEntry?.Id + "），請確認 _pagePrefabs 清單");
					return;
				}
				value = UnityEngine.Object.Instantiate(value2, _pagePrefabRoot);
				if (value.transform is RectTransform rectTransform)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
				_pageInstances.Add(key, value);
			}
			value.SetActive(value: true);
			_activePageInstance = value;
		}

		private void UpdateButtons()
		{
			if (_currentEntry == null)
			{
				if ((bool)_nextPageButton)
				{
					_nextPageButton.gameObject.SetActive(value: false);
				}
				return;
			}
			bool active = _currentEntry.Pages.Count > 1;
			bool interactable = _currentPageIndex > 0;
			bool flag = _currentPageIndex < _currentEntry.Pages.Count - 1;
			if ((bool)_prevButton)
			{
				_prevButton.gameObject.SetActive(active);
				_prevButton.interactable = interactable;
			}
			if ((bool)_nextButton)
			{
				_nextButton.gameObject.SetActive(active);
				_nextButton.interactable = flag;
			}
			if ((bool)_nextPageButton)
			{
				_nextPageButton.gameObject.SetActive(flag);
			}
			if ((bool)_imagePrevZone)
			{
				_imagePrevZone.interactable = interactable;
			}
			if ((bool)_imageNextZone)
			{
				_imageNextZone.interactable = flag;
			}
			if ((bool)_textPrevZone)
			{
				_textPrevZone.interactable = interactable;
			}
			if ((bool)_textNextZone)
			{
				_textNextZone.interactable = flag;
			}
		}

		private void UpdateIndicators()
		{
			if (_indicatorContainer == null || _indicatorPrefab == null)
			{
				return;
			}
			int num = ((_currentEntry != null) ? _currentEntry.Pages.Count : 0);
			if (num <= 1)
			{
				_indicatorContainer.gameObject.SetActive(value: false);
				return;
			}
			_indicatorContainer.gameObject.SetActive(value: true);
			while (_spawnedIndicators.Count < num)
			{
				PPManualPageIndicator pPManualPageIndicator = UnityEngine.Object.Instantiate(_indicatorPrefab, _indicatorContainer);
				_spawnedIndicators.Add(pPManualPageIndicator);
				pPManualPageIndicator.OnSelectedByUser += HandleOnIndicatorSelected;
				if (_indicatorGroup != null && pPManualPageIndicator.Toggle != null)
				{
					_indicatorGroup.AddToggle(pPManualPageIndicator.Toggle);
				}
			}
			for (int i = 0; i < _spawnedIndicators.Count; i++)
			{
				if (i < num)
				{
					_spawnedIndicators[i].gameObject.SetActive(value: true);
					_spawnedIndicators[i].SetPageNumber(i + 1);
					_spawnedIndicators[i].SetActiveState(i == _currentPageIndex);
				}
				else
				{
					_spawnedIndicators[i].gameObject.SetActive(value: false);
				}
			}
			if (_indicatorGroup != null)
			{
				_indicatorGroup.SwitchToToggle(_currentPageIndex, ignoreSameToggle: true, notifyEvent: false, playAudio: false, instantTransition: true);
			}
		}
	}
}
