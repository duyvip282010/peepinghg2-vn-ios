using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPBrowserView : CanvasOpenClose
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("Common UI")]
		[SerializeField]
		protected LButton _searchButton;

		[SerializeField]
		protected LocalizeStringEvent _keywordDisplay;

		[Tooltip("輸入框的文字，需與 _keywordDisplay 指向同一個物件（顯示關鍵字時會直接寫入，不經過本地化元件）")]
		[SerializeField]
		protected TextMeshProUGUI _keywordText;

		[SerializeField]
		protected LocalizedString _defaultKeywordPrompt;

		[Header("No-Result UI")]
		[SerializeField]
		protected LButton _searchButton_NoResult;

		[SerializeField]
		protected LocalizeStringEvent _keywordDisplay_NoResult;

		[Tooltip("查無結果頁輸入框的文字，需與 _keywordDisplay_NoResult 指向同一個物件（顯示關鍵字時會直接寫入，不經過本地化元件）")]
		[SerializeField]
		protected TextMeshProUGUI _keywordText_NoResult;

		[Header("容器")]
		[Tooltip("首頁的UI配置容器")]
		[SerializeField]
		private GameObject _homePageContainer;

		[Tooltip("查無結果的UI配置容器")]
		[SerializeField]
		private GameObject _noResultContainer;

		[Tooltip("存放搜尋結果頁面的容器")]
		[SerializeField]
		protected Transform _webpageContainer;

		[Header("Work State UIs")]
		[SerializeField]
		private GameObject _traineeUI;

		[SerializeField]
		private GameObject _staffUI;

		[SerializeField]
		private GameObject _managerUI;

		[SerializeField]
		private GameObject _bossUI;

		[Header("No Result UI")]
		[ParamLabel("URL 文字")]
		[SerializeField]
		private TextMeshProUGUI _urlText;

		[ParamLabel("查無結果提示 文字")]
		[SerializeField]
		private LocalizeStringEvent _noResultStringEvent;

		[SerializeField]
		private LocalizedString _noResultEntry;

		protected PPWebpageManager _webpageManager;

		protected string _selectedKeyword;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_webpageManager = Singleton<PPMainApplication>.Instance.WebpageManager;
			ShowKeywordPrompt(_defaultKeywordPrompt);
			_searchButton.interactable = false;
			_searchButton_NoResult.interactable = false;
			if (_homePageContainer != null)
			{
				_homePageContainer.SetActive(value: true);
			}
			if (_noResultContainer != null)
			{
				_noResultContainer.SetActive(value: false);
			}
			UpdateWorkStateUI();
		}

		private void UpdateWorkStateUI()
		{
			PPWorkState currentWorkState = Singleton<PPMainApplication>.Instance.GameManager.CurrentWorkState;
			_traineeUI.SetActive(currentWorkState == PPWorkState.Trainee);
			_staffUI.SetActive(currentWorkState == PPWorkState.Staff);
			_managerUI.SetActive(currentWorkState == PPWorkState.Manager);
			_bossUI.SetActive(currentWorkState == PPWorkState.Boss);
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
			_searchButton_NoResult.interactable = flag;
		}

		private void ShowKeywordPrompt(LocalizedString prompt)
		{
			_keywordDisplay.StringReference = prompt;
			_keywordDisplay.enabled = true;
			_keywordDisplay.RefreshString();
			_keywordDisplay_NoResult.StringReference = prompt;
			_keywordDisplay_NoResult.enabled = true;
			_keywordDisplay_NoResult.RefreshString();
		}

		private void ShowSelectedKeyword(string keywordKey)
		{
			string keywordHighlightText = PPExtension.GetKeywordHighlightText(keywordKey);
			_keywordDisplay.enabled = false;
			_keywordText.text = keywordHighlightText;
			_keywordDisplay_NoResult.enabled = false;
			_keywordText_NoResult.text = keywordHighlightText;
		}

		public void HandleOnSearchClick()
		{
			if (string.IsNullOrEmpty(_selectedKeyword))
			{
				return;
			}
			foreach (Transform item in _webpageContainer)
			{
				Object.Destroy(item.gameObject);
			}
			ShowKeywordPrompt(_defaultKeywordPrompt);
			PPBaseWebpageView pPBaseWebpageView = _webpageManager.TryGetWebpage(_selectedKeyword);
			if (pPBaseWebpageView != null)
			{
				SetContainerState(isHomeActive: true);
				PPBaseWebpageView pPBaseWebpageView2 = Object.Instantiate(pPBaseWebpageView, _webpageContainer);
				pPBaseWebpageView2.Initialize(_uILayerManager);
				pPBaseWebpageView2.UpdateView();
				pPBaseWebpageView2.Open();
			}
			else
			{
				SetContainerState(isHomeActive: false);
				UpdateNoResultView();
			}
		}

		private void SetContainerState(bool isHomeActive)
		{
			if (_homePageContainer != null)
			{
				_homePageContainer.SetActive(isHomeActive);
			}
			if (_noResultContainer != null)
			{
				_noResultContainer.SetActive(!isHomeActive);
			}
			if (isHomeActive)
			{
				_urlText.text = "https://www.webportal.com";
			}
		}

		private void UpdateNoResultView()
		{
			string keywordHighlightText = PPExtension.GetKeywordHighlightText(_selectedKeyword);
			string text = KeywordCollectUtil.StripRichTextTags(keywordHighlightText);
			_urlText.text = "https://www.webportal.com/search?q=" + text;
			if (_noResultStringEvent != null)
			{
				_noResultStringEvent.StringReference = _noResultEntry;
				_noResultStringEvent.StringReference.Arguments = new object[1] { keywordHighlightText };
				_noResultStringEvent.RefreshString();
			}
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			Close();
			Object.Destroy(gameObject);
		}
	}
}
