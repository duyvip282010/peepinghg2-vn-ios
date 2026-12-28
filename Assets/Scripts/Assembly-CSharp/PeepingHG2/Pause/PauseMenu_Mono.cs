using System;
using Common.Utilities;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.GameConfiguration;
using PeepingHG2.Manager;
using PeepingHG2.SaveSelection;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

namespace PeepingHG2.Pause
{
	public class PauseMenu_Mono : CanvasOpenClose, IPauseMenu, IMenu, IUILayer
	{
		private IDisposable[] _menuOpenDisposables;

		[Header("Pause Menu")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _resumeButton;

		[SerializeField]
		private LocalizedTextField _resumeText;

		private ReadOnlyLocalizedTextReactiveProperty _resumeText_Reactive;

		[SerializeField]
		private SaveSelectionMenu_Save _saveSelectionMenu_Save;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _saveGameButton;

		[SerializeField]
		private LocalizedTextField _saveGameText;

		private ReadOnlyLocalizedTextReactiveProperty _saveGameText_Reactive;

		[SerializeField]
		private SaveSelectionMenu_Load _saveSelectionMenu_Load;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _loadGameButton;

		[SerializeField]
		private LocalizedTextField _loadGameText;

		private ReadOnlyLocalizedTextReactiveProperty _loadGameText_Reactive;

		[SerializeField]
		private GameConfigMenu _gameConfigMenu;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _gameConfigButton;

		[SerializeField]
		private LocalizedTextField _gameConfigText;

		private ReadOnlyLocalizedTextReactiveProperty _gameConfigText_Reactive;

		[Tooltip("社畜大全（教學手冊）按鈕；只在遊戲場景且設計設定開啟教學手冊時顯示")]
		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _manualButton;

		[SerializeField]
		private LocalizedTextField _manualText;

		private ReadOnlyLocalizedTextReactiveProperty _manualText_Reactive;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _galleryButton;

		[SerializeField]
		private LocalizedTextField _galleryText;

		private ReadOnlyLocalizedTextReactiveProperty _galleryText_Reactive;

		[SerializeField]
		private LocalizedTextButton_TextMeshProUGUI _returnMainMenuButton;

		[SerializeField]
		private LocalizedTextField _returnMainMenuText;

		private ReadOnlyLocalizedTextReactiveProperty _returnMainMenuText_Reactive;

		private const string _contentTextSettingKey = "Content_Normal";

		private GameObject _lastSelectedGameObject;

		private static PPSaveLoadManager SaveLoadManager
		{
			get
			{
				if (!(Singleton<PPMainApplication>.Instance != null))
				{
					return null;
				}
				return Singleton<PPMainApplication>.Instance.SaveLoadManager;
			}
		}

		private static bool IsManualAvailable
		{
			get
			{
				if (PPMenu.Instance != null && Singleton<PPMainApplication>.Instance != null)
				{
					return Singleton<PPMainApplication>.Instance.ManualManager != null;
				}
				return false;
			}
		}

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (_lastSelectedGameObject != null && _lastSelectedGameObject.activeInHierarchy)
				{
					return _lastSelectedGameObject;
				}
				return _resumeButton.gameObject;
			}
		}

		public void SetLocalization(ILocalizationService localizationService)
		{
			_resumeText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _resumeText);
			_saveGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _saveGameText);
			_loadGameText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _loadGameText);
			_gameConfigText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _gameConfigText);
			_manualText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _manualText);
			_galleryText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _galleryText);
			_returnMainMenuText_Reactive = new ReadOnlyLocalizedTextReactiveProperty(localizationService, _returnMainMenuText);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_resumeText_Reactive.Dispose();
			_saveGameText_Reactive.Dispose();
			_loadGameText_Reactive.Dispose();
			_gameConfigText_Reactive.Dispose();
			_manualText_Reactive.Dispose();
			_galleryText_Reactive.Dispose();
			_returnMainMenuText_Reactive.Dispose();
			DisposeOpenClose();
		}

		public override void InitializeResolver(IObjectResolver objectResolver)
		{
			base.InitializeResolver(objectResolver);
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			SetButton_Resume(() =>
			{
				Close(instant: false);
			});
			SetButton_SaveGame(OpenSaveSelection);
			_saveGameButton.interactable = CanSaveGame();
			SetButton_LoadGame(() =>
			{
				_saveSelectionMenu_Load.Open(instant: false);
			});
			SetButton_GameConfig(() =>
			{
				_gameConfigMenu.Open(instant: false);
			});
			SetButton_Manual(OpenManual);
			if (_manualButton != null)
			{
				_manualButton.gameObject.SetActive(IsManualAvailable);
			}
			SetButton_Gallery(OpenGallery);
			if (_galleryButton != null)
			{
				_galleryButton.gameObject.SetActive(Singleton<PPMainApplication>.Instance != null);
			}
			SetButton_ReturnMainMenu(null);
			_menuOpenDisposables = new IDisposable[7]
			{
				_resumeText_Reactive.Subscribe(SetButtonText_Resume),
				_saveGameText_Reactive.Subscribe(SetButtonText_SaveGame),
				_loadGameText_Reactive.Subscribe(SetButtonText_LoadGame),
				_gameConfigText_Reactive.Subscribe(SetButtonText_GameConfig),
				_manualText_Reactive.Subscribe(SetButtonText_Manual),
				_galleryText_Reactive.Subscribe(SetButtonText_Gallery),
				_returnMainMenuText_Reactive.Subscribe(SetButtonText_ReturnMainMenu)
			};
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			if (Singleton<PPSaveSelectionView>.Instance != null && Singleton<PPSaveSelectionView>.Instance.IsShowing)
			{
				Singleton<PPSaveSelectionView>.Instance.Hide();
			}
			ResetButton_Resume();
			ResetButton_SaveGame();
			ResetButton_LoadGame();
			ResetButton_GameConfig();
			ResetButton_Manual();
			ResetButton_Gallery();
			ResetButton_ReturnMainMenu();
			ResetLastSelectedGameObject();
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

		public void SetButton_Resume(Action clickCallback)
		{
			_resumeButton.SetOnClickAction(clickCallback);
		}

		public void ResetButton_Resume()
		{
			_resumeButton.ResetOnClickAction();
		}

		public void SetButtonText_Resume(LocalizedTextProperty textProperty)
		{
			_resumeButton.SetTextProperties(textProperty);
		}

		public void SetButton_SaveGame(Action clickCallback)
		{
			_saveGameButton.SetOnClickAction(() =>
			{
				clickCallback();
				RecordLastSelectedGameObject(_saveGameButton.gameObject);
			});
		}

		public void ResetButton_SaveGame()
		{
			_saveGameButton.ResetOnClickAction();
		}

		public void SetButtonText_SaveGame(LocalizedTextProperty textProperty)
		{
			_saveGameButton.SetTextProperties(textProperty);
		}

		private static bool CanSaveGame()
		{
			return SaveLoadManager?.CanSaveNow ?? false;
		}

		private void OpenSaveSelection()
		{
			if (CanSaveGame())
			{
				if (Singleton<PPSaveSelectionView>.Instance == null)
				{
					PPLog.Error("[PauseMenu] 場景中找不到 PPSaveSelectionView，無法開啟存檔選單。");
					return;
				}
				Singleton<PPSaveSelectionView>.Instance.Init(PPSaveSelectionMode.Save, OnSaveSlotSelected, OnDeleteSave, SaveLoadManager.GetAllSaveData());
				Singleton<PPSaveSelectionView>.Instance.Show();
			}
		}

		private void OnSaveSlotSelected(int slotIndex)
		{
			PPSaveLoadManager saveLoadManager = SaveLoadManager;
			if (saveLoadManager != null)
			{
				saveLoadManager.Save((byte)slotIndex);
				Singleton<PPSaveSelectionView>.Instance.Reload(saveLoadManager.GetAllSaveData());
			}
		}

		private void OnDeleteSave(int slotIndex)
		{
			PPSaveLoadManager saveLoadManager = SaveLoadManager;
			if (saveLoadManager != null)
			{
				saveLoadManager.DeleteSave(slotIndex);
				Singleton<PPSaveSelectionView>.Instance.Reload(saveLoadManager.GetAllSaveData());
			}
		}

		public void SetButton_LoadGame(UnityAction clickCallback)
		{
			_loadGameButton.SetOnClickAction(() =>
			{
				clickCallback();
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

		public void SetButton_Manual(Action clickCallback)
		{
			if (!(_manualButton == null))
			{
				_manualButton.SetOnClickAction(() =>
				{
					clickCallback?.Invoke();
					RecordLastSelectedGameObject(_manualButton.gameObject);
				});
			}
		}

		public void ResetButton_Manual()
		{
			_manualButton?.ResetOnClickAction();
		}

		public void SetButtonText_Manual(LocalizedTextProperty textProperty)
		{
			_manualButton?.SetTextProperties(textProperty);
		}

		private void OpenManual()
		{
			if (IsManualAvailable)
			{
				PPMenu.Instance.ShowManual();
			}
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

		private void OpenGallery()
		{
			if (!(Singleton<PPMainApplication>.Instance == null))
			{
				Singleton<PPMainApplication>.Instance.GoToGallery();
			}
		}

		public void SetButton_ReturnMainMenu(UnityAction clickCallback)
		{
			_returnMainMenuButton.SetOnClickAction(() =>
			{
				clickCallback?.Invoke();
				if (Singleton<PPMainApplication>.Instance != null)
				{
					Singleton<PPMainApplication>.Instance.GoToMainMenu();
				}
				RecordLastSelectedGameObject(_returnMainMenuButton.gameObject);
			});
		}

		public void ResetButton_ReturnMainMenu()
		{
			_returnMainMenuButton.ResetOnClickAction();
		}

		public void SetButtonText_ReturnMainMenu(LocalizedTextProperty textProperty)
		{
			_returnMainMenuButton.SetTextProperties(textProperty);
		}

		public override void OnCancel()
		{
			if (Singleton<PPSaveSelectionView>.Instance != null && Singleton<PPSaveSelectionView>.Instance.IsShowing)
			{
				Singleton<PPSaveSelectionView>.Instance.Hide();
			}
			else
			{
				Close(instant: false);
			}
		}

		private void RecordLastSelectedGameObject(GameObject lastSelectedGameObject)
		{
			_lastSelectedGameObject = lastSelectedGameObject;
		}

		private void ResetLastSelectedGameObject()
		{
			_lastSelectedGameObject = null;
		}
	}
}
