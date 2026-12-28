using System;
using LuXuan.Localization;
using LuXuan.SceneManagement;
using LuXuan.UI;
using R3;
using VContainer.Unity;

namespace PeepingHG2.SaveSelection
{
	public class SaveSelectionPresenter_Save : IStartable, IDisposable
	{
		private readonly ISaveSelection _saveSelection;

		private readonly SaveSelectionMenu_Save _saveMenu;

		private readonly IUILayerManager _uILayerManager;

		private readonly ILocalizationService _localizationService;

		private readonly ISceneBuilder _sceneBuilder;

		private DisposableBag _menuOpenDisposableBag;

		public SaveSelectionPresenter_Save(ISaveSelection saveSelection, SaveSelectionMenu_Save saveSelectionMenu, IUILayerManager uILayerManager, ILocalizationService localizationService, ISceneBuilder sceneBuilder)
		{
			_saveSelection = saveSelection;
			_saveMenu = saveSelectionMenu;
			_uILayerManager = uILayerManager;
			_localizationService = localizationService;
			_sceneBuilder = sceneBuilder;
			_saveMenu.SetLocalization(_localizationService);
			_saveMenu.InstantiateSaveSlots(_saveSelection.TotalSaveSlot);
			_saveMenu.BeforeOpened += OnBeforeOpened_SaveSelectionMenu;
			_saveMenu.BeforeClosed += OnBeforeClosed_SaveSelectionMenu;
			_sceneBuilder.BeforeLoadAndBuild += BeforeLoadAndBuild;
		}

		public void Start()
		{
			if (!_saveMenu.IsInitialized)
			{
				_saveMenu.Initialize(_uILayerManager);
			}
		}

		public void Dispose()
		{
			_saveMenu.BeforeOpened -= OnBeforeOpened_SaveSelectionMenu;
			_saveMenu.BeforeClosed -= OnBeforeClosed_SaveSelectionMenu;
			_sceneBuilder.BeforeLoadAndBuild -= BeforeLoadAndBuild;
			_menuOpenDisposableBag.Dispose();
		}

		public void OpenSaveSelectionMenu()
		{
			_saveMenu.Open(instant: false);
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
			ISaveSelectionSlot saveSlot = _saveMenu.GetSaveSlot(info.SlotIndex);
			saveSlot.SetSlotInfo(info);
			saveSlot.SetConfirmButton(!info.IsAutoSaveSlot, OnConfirmButtonClicked);
			saveSlot.SetDeleteButton(!info.GameInfo.IsEmpty && !info.IsAutoSaveSlot, OnDeleteButtonClicked);
		}

		private void OnConfirmButtonClicked(SaveSelectionInfo info)
		{
			_saveSelection.SaveSlot(info);
		}

		private void OnDeleteButtonClicked(SaveSelectionInfo info)
		{
			_saveSelection.DeleteSlot(info);
		}

		private void BeforeLoadAndBuild(string sceneName)
		{
			_saveMenu.Close(instant: false, checkIfOpened: true, notify: true, playAudio: false);
		}
	}
}
