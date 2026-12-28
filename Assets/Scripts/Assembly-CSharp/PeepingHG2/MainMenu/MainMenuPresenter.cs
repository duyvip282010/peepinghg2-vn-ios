using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.SceneManagement;
using LuXuan.UI;
using PeepingHG2.SaveSystem;
using VContainer.Unity;

namespace PeepingHG2.MainMenu
{
	public class MainMenuPresenter : IStartable, IDisposable
	{
		private readonly MainMenuModel _mainMenuModel;

		private readonly MainMenu _mainMenu;

		private readonly IUILayerManager _uiLayerManager;

		private readonly ILocalizationService _localizationService;

		private readonly ISceneBuilder _sceneBuilder;

		private bool _pendingDemoSaveRemovedPopup;

		public MainMenuPresenter(MainMenuModel mainMenuModel, MainMenu mainMenu, IUILayerManager uiLayerManager, ILocalizationService localizationService, ISceneBuilder sceneBuilder)
		{
			_mainMenuModel = mainMenuModel;
			_mainMenu = mainMenu;
			_uiLayerManager = uiLayerManager;
			_localizationService = localizationService;
			_sceneBuilder = sceneBuilder;
			_mainMenu.SetLocalization(_localizationService);
			_mainMenu.BeforeOpened += OnBeforeOpened_MainMenu;
			_mainMenu.AfterOpened += OnAfterOpened_MainMenu;
			_mainMenu.AfterClosed += OnAfterClosed_MainMenu;
			_mainMenu.HaveAnySaveData = _mainMenuModel.HaveAnyGameSaveData;
		}

		public void Start()
		{
			_mainMenu.Initialize(_uiLayerManager);
			_mainMenu.Open(instant: false);
		}

		public void Dispose()
		{
			_mainMenu.BeforeOpened -= OnBeforeOpened_MainMenu;
			_mainMenu.AfterOpened -= OnAfterOpened_MainMenu;
			_mainMenu.AfterClosed -= OnAfterClosed_MainMenu;
		}

		private void OnBeforeOpened_MainMenu()
		{
			Dictionary<int, SavedRecordData_Game> allSaveData = _mainMenuModel.GetAllSaveData();
			if (_mainMenuModel.ConsumeRemovedDemoSaves())
			{
				_pendingDemoSaveRemovedPopup = true;
			}
			_mainMenu.SetButton_NewGame(_mainMenuModel.TryStartNewGame);
			_mainMenu.SetButton_LoadGame(OnSlotSelected_LoadGame, OnDeleteSave, allSaveData);
			_mainMenu.SetButton_ContinueGame(_mainMenuModel.CanContinueGame(), _mainMenuModel.ContinueGame);
			_mainMenu.SetButton_Gallery(_mainMenuModel.OpenGallery);
			_mainMenu.SetButton_Credits(_mainMenuModel.PlayCredits);
			_mainMenu.SetButton_ExitGame(_mainMenuModel.ExitGame);
			_mainMenu.SetButton_ExternalLinks(_mainMenuModel.OpenExternalUrl);
		}

		private void OnAfterOpened_MainMenu()
		{
			if (_pendingDemoSaveRemovedPopup)
			{
				_pendingDemoSaveRemovedPopup = false;
				_mainMenuModel.ShowDemoSaveRemovedPopup();
			}
		}

		private void OnAfterClosed_MainMenu()
		{
			_mainMenu.ResetButton_NewGame();
			_mainMenu.ResetButton_LoadGame();
			_mainMenu.ResetButton_ContinueGame();
			_mainMenu.ResetButton_Gallery();
			_mainMenu.ResetButton_Credits();
			_mainMenu.ResetButton_ExitGame();
			_mainMenu.ResetButton_ExternalLinks();
		}

		private void OnSlotSelected_LoadGame(int slotIndex)
		{
			_mainMenuModel.LoadGame((byte)slotIndex);
		}

		private void OnDeleteSave(int slotIndex)
		{
			_mainMenuModel.DeleteSave(slotIndex);
			Dictionary<int, SavedRecordData_Game> allSaveData = _mainMenuModel.GetAllSaveData();
			_mainMenu.ReloadSaveList(allSaveData);
			_mainMenu.SetButton_ContinueGame(_mainMenuModel.CanContinueGame(), _mainMenuModel.ContinueGame);
		}
	}
}
