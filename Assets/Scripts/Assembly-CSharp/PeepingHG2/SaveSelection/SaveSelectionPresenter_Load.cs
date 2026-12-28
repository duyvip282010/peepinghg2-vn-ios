using System;
using LuXuan.Localization;
using LuXuan.SceneManagement;
using LuXuan.UI;
using R3;
using VContainer.Unity;

namespace PeepingHG2.SaveSelection
{
	public class SaveSelectionPresenter_Load : IStartable, IDisposable
	{
		private readonly ISaveSelection _saveSelection;

		private readonly SaveSelectionMenu_Load _loadMenu;

		private readonly IUILayerManager _uILayerManager;

		private readonly ILocalizationService _localizationService;

		private readonly ISceneBuilder _sceneBuilder;

		private DisposableBag _menuOpenDisposableBag;

		public SaveSelectionPresenter_Load(ISaveSelection saveSelection, SaveSelectionMenu_Load saveSelectionMenu, IUILayerManager uILayerManager, ILocalizationService localizationService, ISceneBuilder sceneBuilder)
		{
			_saveSelection = saveSelection;
			_loadMenu = saveSelectionMenu;
			_uILayerManager = uILayerManager;
			_localizationService = localizationService;
			_sceneBuilder = sceneBuilder;
			_loadMenu.SetLocalization(_localizationService);
			_loadMenu.InstantiateSaveSlots(_saveSelection.TotalSaveSlot);
			_loadMenu.BeforeOpened += OnBeforeOpened_SaveSelectionMenu;
			_loadMenu.BeforeClosed += OnBeforeClosed_SaveSelectionMenu;
			_sceneBuilder.BeforeLoadAndBuild += BeforeLoadAndBuild;
		}

		public void Start()
		{
			if (!_loadMenu.IsInitialized)
			{
				_loadMenu.Initialize(_uILayerManager);
			}
		}

		public void Dispose()
		{
			_loadMenu.BeforeOpened -= OnBeforeOpened_SaveSelectionMenu;
			_loadMenu.BeforeClosed -= OnBeforeClosed_SaveSelectionMenu;
			_sceneBuilder.BeforeLoadAndBuild -= BeforeLoadAndBuild;
			_menuOpenDisposableBag.Dispose();
		}

		public void OpenSaveSelectionMenu()
		{
			_loadMenu.Open(instant: false);
		}

		private void OnBeforeOpened_SaveSelectionMenu()
		{
			_menuOpenDisposableBag = default;
			for (int i = 0; i < _saveSelection.TotalSaveSlot; i++)
			{
				_saveSelection.SubscribeSaveSelectionInfo((byte)i, SetSaveSlot).AddTo(ref _menuOpenDisposableBag);
			}
		}

		private void OnBeforeClosed_SaveSelectionMenu()
		{
			_menuOpenDisposableBag.Dispose();
		}

		private void SetSaveSlot(SaveSelectionInfo info)
		{
			ISaveSelectionSlot saveSlot = _loadMenu.GetSaveSlot(info.SlotIndex);
			saveSlot.SetSlotInfo(info);
			saveSlot.SetConfirmButton(!info.GameInfo.IsEmpty, OnConfirmButtonClicked);
			saveSlot.SetDeleteButton(!info.GameInfo.IsEmpty && !info.IsAutoSaveSlot, OnDeleteButtonClicked);
		}

		private void OnConfirmButtonClicked(SaveSelectionInfo info)
		{
			_saveSelection.LoadSlot(info);
		}

		private void OnDeleteButtonClicked(SaveSelectionInfo info)
		{
			_saveSelection.DeleteSlot(info);
		}

		private void BeforeLoadAndBuild(string sceneName)
		{
			_loadMenu.Close(instant: false, checkIfOpened: true, notify: true, playAudio: false);
		}
	}
}
