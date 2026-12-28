using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using LuXuan.PopupWindow;
using LuXuan.SaveSystem;
using LuXuan.SceneManagement;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.MainMenu
{
	public class MainMenuModel
	{
		private readonly ISceneBuilder _sceneBuilder;

		private readonly ISceneService _sceneService;

		private readonly IGlobalPopupWindowManager _globalPopupWindowManager;

		private readonly SaveService_Config _configSave;

		private readonly SaveService_Game _gameSave;

		private Dictionary<int, SavedRecordData_Game> _cachedSaveData = new Dictionary<int, SavedRecordData_Game>();

		public MainMenuModel(ISceneBuilder sceneBuilder, ISceneService sceneService, IGlobalPopupWindowManager globalPopupWindowManager, SaveService_Config configSave, SaveService_Game gameSave)
		{
			_sceneBuilder = sceneBuilder;
			_sceneService = sceneService;
			_globalPopupWindowManager = globalPopupWindowManager;
			_configSave = configSave;
			_gameSave = gameSave;
		}

		public Dictionary<int, SavedRecordData_Game> GetAllSaveData()
		{
			_cachedSaveData.Clear();
			for (byte b = 0; b < _gameSave.MaxSaveFiles; b++)
			{
				if (_gameSave.HasData(b))
				{
					var (loadResult, savedRecordData_Game) = _gameSave.LoadRecordData(b);
					if (loadResult == LoadResult.Success && savedRecordData_Game != null)
					{
						_cachedSaveData.Add(b, savedRecordData_Game);
					}
				}
			}
			return _cachedSaveData;
		}

		public bool ConsumeRemovedDemoSaves()
		{
			return _gameSave.ConsumeRemovedPreReleaseSaves();
		}

		public void ShowDemoSaveRemovedPopup()
		{
			PopupWindowSetting_MutiOptions popupWindowSetting_MutiOptions = new PopupWindowSetting_MutiOptions();
			popupWindowSetting_MutiOptions.Title = new LocalizedString("UI", "DemoSaveRemoved_Title");
			popupWindowSetting_MutiOptions.Message = new LocalizedString("UI", "DemoSaveRemoved_Message");
			popupWindowSetting_MutiOptions.ButtonSettings = new PopupWindowButtonSetting[1]
			{
				new PopupWindowButtonSetting(new LocalizedString("UI", "Confirm"), null)
			};
			popupWindowSetting_MutiOptions.ButtonSettingOnCancel = 0;
			PopupWindowSetting_MutiOptions setting = popupWindowSetting_MutiOptions;
			_globalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
		}

		public bool HaveAnyGameSaveData()
		{
			return _gameSave.HaveAnyData();
		}

		public bool CanContinueGame()
		{
			if (_gameSave.HasData(0))
			{
				return _cachedSaveData.ContainsKey(0);
			}
			return false;
		}

		public void ContinueGame()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				if (_cachedSaveData.TryGetValue(0, out var value))
				{
					_gameSave.LoadFromCache(0, value);
				}
				else
				{
					_gameSave.Load(0);
				}
				_sceneBuilder.LoadAndBuildAsync("1F_Hall").Forget();
			}
		}

		public void TryStartNewGame()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				if (!_gameSave.HasData(0))
				{
					StartNewGame();
					return;
				}
				PopupWindowSetting_MutiOptions popupWindowSetting_MutiOptions = new PopupWindowSetting_MutiOptions();
				popupWindowSetting_MutiOptions.Title = new LocalizedString("UI", "NewGame_OverrideAutoSave_Title");
				popupWindowSetting_MutiOptions.Message = new LocalizedString("UI", "NewGame_OverrideAutoSave_Message");
				popupWindowSetting_MutiOptions.ButtonSettings = new PopupWindowButtonSetting[2]
				{
					new PopupWindowButtonSetting(new LocalizedString("UI", "NewGame_OverrideAutoSave_Override"), StartNewGame),
					new PopupWindowButtonSetting(new LocalizedString("UI", "Cancel"), null)
				};
				popupWindowSetting_MutiOptions.ButtonSettingOnCancel = 1;
				PopupWindowSetting_MutiOptions setting = popupWindowSetting_MutiOptions;
				_globalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			}
		}

		private void StartNewGame()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				_gameSave.Delete(0, clearCurrentRecordData: true);
				_cachedSaveData.Remove(0);
				_configSave.SetLastSavedGameSlot(0);
				_configSave.Save();
				PPOpeningCinematicLoader.RequestPreload();
				_sceneBuilder.LoadAndBuildAsync("1F_Hall").Forget();
			}
		}

		public void LoadGame(byte slotIndex)
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				if (_cachedSaveData.TryGetValue(slotIndex, out var value))
				{
					_gameSave.LoadFromCache(slotIndex, value);
				}
				else
				{
					_gameSave.Load(slotIndex);
				}
				_configSave.SetLastSavedGameSlot(slotIndex);
				_configSave.Save();
				_sceneBuilder.LoadAndBuildAsync("1F_Hall").Forget();
			}
		}

		public void DeleteSave(int slotIndex)
		{
			_gameSave.Delete((byte)slotIndex, clearCurrentRecordData: true);
			_cachedSaveData.Remove(slotIndex);
		}

		public void OpenGallery()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				_sceneBuilder.LoadAndBuildAsync(_sceneService.GetSingleSceneName(SceneType.Gallery)).Forget();
			}
		}

		public void PlayCredits()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				_sceneBuilder.LoadAndBuildAsync(_sceneService.GetSingleSceneName(SceneType.Credits)).Forget();
			}
		}

		public void OpenExternalUrl(string url)
		{
			if (!string.IsNullOrWhiteSpace(url))
			{
				Application.OpenURL(url);
			}
		}

		public void ExitGame()
		{
			Application.Quit();
		}
	}
}
