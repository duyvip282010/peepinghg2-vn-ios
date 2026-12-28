using System.Collections.Generic;
using LuXuan.UI;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPPlateLookupView : PPBaseWebpageView
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("查詢 UI")]
		[SerializeField]
		protected LButton _searchButton;

		[SerializeField]
		protected LocalizeStringEvent _keywordDisplay;

		[Tooltip("輸入框的文字，需與 _keywordDisplay 指向同一個物件（顯示關鍵字時會直接寫入，不經過本地化元件）")]
		[SerializeField]
		protected TextMeshProUGUI _keywordText;

		[SerializeField]
		protected LocalizedString _defaultKeywordPrompt;

		[Header("查無結果 UI")]
		[ParamLabel("查無結果提示（輸入框下方那一行）")]
		[SerializeField]
		protected GameObject _noResultRoot;

		[SerializeField]
		protected LocalizeStringEvent _noResultStringEvent;

		[SerializeField]
		protected LocalizedString _noResultEntry;

		[Header("車主資料 Popup")]
		[ParamLabel("Popup 生成容器（留空則生成在此物件底下）")]
		[SerializeField]
		protected Transform _popupContainer;

		[Header("資料設定")]
		[ParamLabel("車牌查詢設定資料")]
		[SerializeField]
		protected PPPlateLookupDataMeta _lookupData;

		protected string _selectedKeyword;

		protected PPPlateOwnerPopupView _currentPopup;

		private readonly Dictionary<string, PPPlateOwnerPopupView> _lookupTable = new Dictionary<string, PPPlateOwnerPopupView>();

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			BuildLookupTable();
			ShowKeywordPrompt(_defaultKeywordPrompt);
			_searchButton.interactable = false;
			SetNoResultVisible(visible: false);
		}

		private void BuildLookupTable()
		{
			_lookupTable.Clear();
			if (_lookupData == null || _lookupData.PlateLookups == null)
			{
				return;
			}
			foreach (PPPlateLookupMeta plateLookup in _lookupData.PlateLookups)
			{
				if (plateLookup != null && !PPKeywordId.IsNullOrEmpty(plateLookup.keyword) && !_lookupTable.ContainsKey(plateLookup.keyword))
				{
					_lookupTable.Add(plateLookup.keyword, plateLookup.ownerPopupPrefab);
				}
			}
		}

		public virtual void HandleOnKeywordInputClick()
		{
			PPMenu.Instance.ShowInvestigationMenu(HandleOnKeywordSelected);
		}

		protected virtual void HandleOnKeywordSelected(string selectedKeyword)
		{
			_selectedKeyword = selectedKeyword;
			bool flag = !string.IsNullOrEmpty(selectedKeyword);
			if (flag)
			{
				ShowSelectedKeyword(selectedKeyword);
			}
			else
			{
				ShowKeywordPrompt(_defaultKeywordPrompt);
			}
			_searchButton.interactable = flag;
			SetNoResultVisible(visible: false);
		}

		private void ShowKeywordPrompt(LocalizedString prompt)
		{
			_keywordDisplay.StringReference = prompt;
			_keywordDisplay.enabled = true;
			_keywordDisplay.RefreshString();
		}

		private void ShowSelectedKeyword(string keywordKey)
		{
			_keywordDisplay.enabled = false;
			_keywordText.text = PPExtension.GetKeywordHighlightText(keywordKey);
		}

		public void HandleOnSearchClick()
		{
			if (!string.IsNullOrEmpty(_selectedKeyword))
			{
				_lookupTable.TryGetValue(_selectedKeyword, out var value);
				if (value != null)
				{
					SetNoResultVisible(visible: false);
					ShowOwnerPopup(value);
				}
				else
				{
					UpdateNoResultView();
				}
			}
		}

		private void ShowOwnerPopup(PPPlateOwnerPopupView popupPrefab)
		{
			if (_currentPopup != null)
			{
				Object.Destroy(_currentPopup.gameObject);
				_currentPopup = null;
			}
			Transform parent = ((_popupContainer != null) ? _popupContainer : transform);
			_currentPopup = Object.Instantiate(popupPrefab, parent);
			_currentPopup.Initialize(_uILayerManager);
			_currentPopup.UpdateView(_selectedKeyword);
			_currentPopup.Open();
		}

		private void UpdateNoResultView()
		{
			string keywordHighlightText = PPExtension.GetKeywordHighlightText(_selectedKeyword);
			if (_noResultStringEvent != null)
			{
				_noResultStringEvent.StringReference = _noResultEntry;
				_noResultStringEvent.StringReference.Arguments = new object[1] { keywordHighlightText };
				_noResultStringEvent.RefreshString();
			}
			SetNoResultVisible(visible: true);
		}

		private void SetNoResultVisible(bool visible)
		{
			if (_noResultRoot != null)
			{
				_noResultRoot.SetActive(visible);
			}
		}
	}
}
