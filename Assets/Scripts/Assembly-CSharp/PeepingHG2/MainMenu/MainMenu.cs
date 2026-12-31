using System;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.CharacterCreation;
using PeepingHG2.GameConfiguration;
using PeepingHG2.Manager;
using PeepingHG2.SaveSelection;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Events;

namespace PeepingHG2.MainMenu
{
	public class MainMenu : CanvasOpenClose
	{
		private IDisposable[] _menuOpenDisposables;

		[Header("Continue Game")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _continueGameButton;

		[SerializeField]
		private LocalizedTextField _continueGameText;

		private ReadOnlyLocalizedTextReactiveProperty _continueGameText_Reactive;

		[Header("New Game")]
		[SerializeField]
		private CharacterCreationMenu _characterCreationMenu;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _newGameButton;

		[SerializeField]
		private LocalizedTextField _newGameText;

		private ReadOnlyLocalizedTextReactiveProperty _newGameText_Reactive;

		[Header("Load Game")]
		[SerializeField]
		private SaveSelectionMenu_Load _saveSelectionMenu_Load;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _loadGameButton;

		[SerializeField]
		private LocalizedTextField _loadGameText;

		private ReadOnlyLocalizedTextReactiveProperty _loadGameText_Reactive;

		[Header("Options")]
		[SerializeField]
		private GameConfigMenu _gameConfigMenu;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _gameConfigButton;

		[SerializeField]
		private LocalizedTextField _gameConfigText;

		private ReadOnlyLocalizedTextReactiveProperty _gameConfigText_Reactive;

		[Header("Gallery")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _galleryButton;

		[SerializeField]
		private LocalizedTextField _galleryText;

		[SerializeField]
		private GameObject _galleryBadgeIcon;

		private ReadOnlyLocalizedTextReactiveProperty _galleryText_Reactive;

		private SaveService_Gallery _gallerySaveSubscription;

		[Header("Credits")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _creditsButton;

		[SerializeField]
		private LocalizedTextField _creditsText;

		private ReadOnlyLocalizedTextReactiveProperty _creditsText_Reactive;

		[Header("Exit")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _exitGameButton;

		[SerializeField]
		private LocalizedTextField _exitGameText;

		private ReadOnlyLocalizedTextReactiveProperty _exitGameText_Reactive;

		[Header("External Links")]
		[SerializeField]
		private LButton _wishlistButton;

		[Tooltip("Steam 商店頁。填 steam://store/<AppID> 會直接在 Steam 用戶端開（玩家已登入，可直接加願望清單）；填 https://store.steampowered.com/app/<AppID>/ 則開預設瀏覽器。留空時按鈕隱藏。")]
		[SerializeField]
		private string _wishlistUrl;

		[SerializeField]
		private LButton _discordButton;

		[Tooltip("Discord 永久邀請連結（到期時間「永不」、使用次數「無限制」）。留空時按鈕隱藏。")]
		[SerializeField]
		private string _discordUrl;

		private GameObject _lastSelectedGameObject;

		public Func<bool> HaveAnySaveData;

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (_lastSelectedGameObject != null)
				{
					return _lastSelectedGameObject;
				}
				if (!HaveAnySaveData())
				{
					return _newGameButton.gameObject;
				}
				return _continueGameButton.gameObject;
			}
		}

		public void SetLocalization(ILocalizationService localizationService)
		{
			_continueGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _continueGameText);
			_newGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _newGameText);
			_loadGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _loadGameText);
			_gameConfigText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _gameConfigText);
			_galleryText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _galleryText);
			_creditsText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _creditsText);
			_exitGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _exitGameText);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_continueGameText_Reactive?.Dispose();
			_newGameText_Reactive?.Dispose();
			_loadGameText_Reactive?.Dispose();
			_gameConfigText_Reactive?.Dispose();
			_galleryText_Reactive?.Dispose();
			_creditsText_Reactive?.Dispose();
			_exitGameText_Reactive?.Dispose();
			DisposeOpenClose();
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			SetButton_GameConfig(() =>
			{
				_gameConfigMenu.Open(instant: false);
			});
			SubscribeGalleryBadge();
			_menuOpenDisposables = new IDisposable[7]
			{
				_continueGameText_Reactive.Subscribe(SetButtonText_ContinueGame),
				_newGameText_Reactive.Subscribe(SetButtonText_NewGame),
				_loadGameText_Reactive.Subscribe(SetButtonText_LoadGame),
				_gameConfigText_Reactive.Subscribe(SetButtonText_GameConfig),
				_galleryText_Reactive.Subscribe(SetButtonText_Gallery),
				_creditsText_Reactive.Subscribe(SetButtonText_Credits),
				_exitGameText_Reactive.Subscribe(SetButtonText_ExitGame)
			};
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			ResetButton_NewGame();
			ResetButton_LoadGame();
			ResetButton_GameConfig();
			ResetButton_Gallery();
			ResetButton_ExitGame();
			ResetButton_ExternalLinks();
			UnsubscribeGalleryBadge();
			DisposeOpenClose();
		}

		private void DisposeOpenClose()
		{
			if (_menuOpenDisposables != null)
			{
				IDisposable[] menuOpenDisposables = _menuOpenDisposables;
				for (int i = 0; i < menuOpenDisposables.Length; i++)
				{
					menuOpenDisposables[i].Dispose();
				}
			}
		}

		public void SetButton_ContinueGame(bool activate, UnityAction clickCallback)
		{
			if (_continueGameButton.gameObject.activeSelf != activate)
			{
				_continueGameButton.gameObject.SetActive(activate);
			}
			if (activate)
			{
				_continueGameButton.SetOnClickAction(() =>
				{
					clickCallback();
					RecordLastSelectedGameObject(_continueGameButton.gameObject);
				});
			}
		}

		public void ResetButton_ContinueGame()
		{
			_continueGameButton.gameObject.SetActive(value: false);
			_continueGameButton.ResetOnClickAction();
		}

		public void SetButtonText_ContinueGame(LocalizedTextProperty textProperty)
		{
			_continueGameButton.SetTextProperties(textProperty);
		}

		public void SetButton_NewGame(UnityAction clickCallback)
		{
			_newGameButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_newGameButton.gameObject);
			});
		}

		public void ResetButton_NewGame()
		{
			_newGameButton.ResetOnClickAction();
		}

		public void SetButtonText_NewGame(LocalizedTextProperty textProperty)
		{
			_newGameButton.SetTextProperties(textProperty);
		}

		public void SetButton_LoadGame(UnityAction<int> slotSelectionCallback, UnityAction<int> deleteCallback, Dictionary<int, SavedRecordData_Game> saveDatas)
		{
			_loadGameButton.SetOnClickAction(() =>
			{
				Singleton<PPSaveSelectionView>.Instance.Init(PPSaveSelectionMode.Load, slotSelectionCallback, deleteCallback, saveDatas);
				Singleton<PPSaveSelectionView>.Instance.Show();
				RecordLastSelectedGameObject(_loadGameButton.gameObject);
			});
		}

		public void ResetButton_LoadGame()
		{
			_loadGameButton.ResetOnClickAction();
		}

		public void SetButtonText_LoadGame(LocalizedTextProperty textProperty)
		{
			_loadGameButton.SetTextProperties(textProperty);
		}

		public void ReloadSaveList(Dictionary<int, SavedRecordData_Game> saveDatas)
		{
			Singleton<PPSaveSelectionView>.Instance.Reload(saveDatas);
		}

		public void SetButton_GameConfig(UnityAction clickCallback)
		{
			_gameConfigButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_gameConfigButton.gameObject);
			});
		}

		public void ResetButton_GameConfig()
		{
			_gameConfigButton.ResetOnClickAction();
		}

		public void SetButtonText_GameConfig(LocalizedTextProperty textProperty)
		{
			_gameConfigButton.SetTextProperties(textProperty);
		}

		public void SetButton_Gallery(UnityAction clickCallback)
		{
			_galleryButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_galleryButton.gameObject);
			});
		}

		public void ResetButton_Gallery()
		{
			_galleryButton.ResetOnClickAction();
		}

		public void SetButtonText_Gallery(LocalizedTextProperty textProperty)
		{
			_galleryButton.SetTextProperties(textProperty);
		}

		private void SubscribeGalleryBadge()
		{
			if (!(Singleton<PPRootApplication>.Instance == null))
			{
				_gallerySaveSubscription = Singleton<PPRootApplication>.Instance.GallerySave;
				if (_gallerySaveSubscription != null)
				{
					_gallerySaveSubscription.OnGalleryUpdated += RefreshGalleryBadge;
					RefreshGalleryBadge();
				}
			}
		}

		private void UnsubscribeGalleryBadge()
		{
			if (_gallerySaveSubscription != null)
			{
				_gallerySaveSubscription.OnGalleryUpdated -= RefreshGalleryBadge;
				_gallerySaveSubscription = null;
			}
		}

		private void RefreshGalleryBadge()
		{
			if (!(_galleryBadgeIcon == null))
			{
				bool active = _gallerySaveSubscription != null && _gallerySaveSubscription.HasAnyNew();
				_galleryBadgeIcon.SetActive(active);
			}
		}

		public void SetButton_Credits(UnityAction clickCallback)
		{
			_creditsButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_creditsButton.gameObject);
			});
		}

		public void ResetButton_Credits()
		{
			_creditsButton.ResetOnClickAction();
		}

		public void SetButtonText_Credits(LocalizedTextProperty textProperty)
		{
			_creditsButton.SetTextProperties(textProperty);
		}

		public void SetButton_ExitGame(UnityAction clickCallback)
		{
			_exitGameButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_exitGameButton.gameObject);
			});
		}

		public void ResetButton_ExitGame()
		{
			_exitGameButton.ResetOnClickAction();
		}

		public void SetButtonText_ExitGame(LocalizedTextProperty textProperty)
		{
			_exitGameButton.SetTextProperties(textProperty);
		}

		public void SetButton_ExternalLinks(UnityAction<string> openUrlCallback)
		{
			SetLinkButton(_wishlistButton, _wishlistUrl, openUrlCallback);
			SetLinkButton(_discordButton, _discordUrl, openUrlCallback);
		}

		public void ResetButton_ExternalLinks()
		{
			if (_wishlistButton != null)
			{
				_wishlistButton.ResetOnClickAction();
			}
			if (_discordButton != null)
			{
				_discordButton.ResetOnClickAction();
			}
		}

		private void SetLinkButton(LButton button, string url, UnityAction<string> openUrlCallback)
		{
			if (button == null)
			{
				return;
			}
			bool flag = !string.IsNullOrWhiteSpace(url);
			if (button.gameObject.activeSelf != flag)
			{
				button.gameObject.SetActive(flag);
			}
			if (flag)
			{
				button.SetOnClickAction(() =>
				{
					openUrlCallback(url.Trim());
					RecordLastSelectedGameObject(button.gameObject);
				});
			}
		}

		public override void OnCancel()
		{
		}

		private void RecordLastSelectedGameObject(GameObject lastSelectedGameObject)
		{
			_lastSelectedGameObject = lastSelectedGameObject;
		}
	}
}
