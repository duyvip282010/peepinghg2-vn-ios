using System;
using Cysharp.Threading.Tasks;
using LuXuan.Localization;
using LuXuan.PopupWindow;
using LuXuan.SaveSystem;
using LuXuan.SceneManagement;
using PeepingHG2.SaveSystem;
using R3;
using UnityEngine.Localization;

namespace PeepingHG2.SaveSelection
{
	public class SaveSelection : ISaveSelection, IDisposable
	{
		private readonly ISceneBuilder _sceneBuilder;

		private readonly ILocalizationService _localizationService;

		private readonly IGlobalPopupWindowManager _globalPopupWindowManager;

		private readonly SaveService_Game _gameSave;

		private ReactiveProperty<SaveSelectionInfo>[] _saveSelectionInfos;

		public int TotalSaveSlot => _gameSave.MaxSaveFiles;

		public SaveSelection(ISceneBuilder sceneBuilder, ILocalizationService localizationService, IGlobalPopupWindowManager globalPopupWindowManager, SaveService_Game gameSave)
		{
			_sceneBuilder = sceneBuilder;
			_localizationService = localizationService;
			_globalPopupWindowManager = globalPopupWindowManager;
			_gameSave = gameSave;
			InitSaveSelectionInfos();
		}

		public void Dispose()
		{
		}

		private void InitSaveSelectionInfos()
		{
			_saveSelectionInfos = new ReactiveProperty<SaveSelectionInfo>[TotalSaveSlot];
			for (int i = 0; i < TotalSaveSlot; i++)
			{
				_saveSelectionInfos[i] = new ReactiveProperty<SaveSelectionInfo>(GetSaveSelectionInfo((byte)i));
			}
		}

		public IDisposable SubscribeSaveSelectionInfo(byte slotIndex, Action<SaveSelectionInfo> onNext)
		{
			return _saveSelectionInfos[slotIndex].Subscribe(onNext);
		}

		private SaveSelectionInfo GetSaveSelectionInfo(byte slotIndex)
		{
			string slotIndexText;
			if (IsAutoSaveSlot(slotIndex))
			{
				slotIndexText = (IsAutoSaveSlot(slotIndex) ? _localizationService.GetLocalizedString(new LocalizationKey("UI", "SaveSelectionMenu_Auto")) : slotIndex.ToString());
			}
			else
			{
				slotIndexText = slotIndex.ToString();
			}
			SaveSelectionInfo info = new SaveSelectionInfo
			{
				SlotIndex = slotIndex,
				SlotIndexText = slotIndexText,
				IsAutoSaveSlot = IsAutoSaveSlot(slotIndex),
				EmptyText = new LocalizedString("UI", "SaveSelectionMenu_Empty")
			};
			if (IsSaveSlotExist(slotIndex))
			{
				var (loadResult, gameData) = _gameSave.LoadRecordData(slotIndex);
				if (loadResult == LoadResult.Success)
				{
					UpdateSaveSelectionInfoFromGameData(ref info, gameData);
				}
			}
			else
			{
				info.ClearGameInfo();
			}
			return info;
		}

		private void UpdateSaveSelectionInfoFromGameData(ref SaveSelectionInfo info, SavedRecordData_Game gameData)
		{
			info.GameInfo.PlayerNameText = "Foo";
			info.GameInfo.SaveTimeText = TranslateDateTimeToString(gameData.SaveTime);
			info.GameInfo.OwnMoneyText = $"${0f}";
			LocalizedString jobTitleText = new LocalizedString("UI", "SaveSelectionMenu_JobTitle");
			info.GameInfo.JobTitleText = jobTitleText;
		}

		public void SaveSlot(SaveSelectionInfo info)
		{
			if (IsSaveSlotExist(info.SlotIndex))
			{
				PopupWindowSetting_MutiOptions popupWindowSetting_MutiOptions = new PopupWindowSetting_MutiOptions();
				popupWindowSetting_MutiOptions.Title = new LocalizedString("UI", "SaveSelectionMenu_OverrideSave_Title");
				popupWindowSetting_MutiOptions.Message = new LocalizedString("UI", "SaveSelectionMenu_OverrideSave_Message");
				popupWindowSetting_MutiOptions.ButtonSettings = new PopupWindowButtonSetting[2]
				{
					new PopupWindowButtonSetting(new LocalizedString("UI", "SaveSelectionMenu_OverrideSave_Override"), () =>
					{
						SaveSlotInternal(info);
					}),
					new PopupWindowButtonSetting(new LocalizedString("UI", "Cancel"), null)
				};
				popupWindowSetting_MutiOptions.ButtonSettingOnCancel = 1;
				PopupWindowSetting_MutiOptions setting = popupWindowSetting_MutiOptions;
				_globalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			}
			else
			{
				SaveSlotInternal(info);
			}
		}

		private void SaveSlotInternal(SaveSelectionInfo info)
		{
			_gameSave.Save(info.SlotIndex);
			SaveSelectionInfo info2 = info;
			SavedRecordData_Game recordData = _gameSave.GetRecordData();
			UpdateSaveSelectionInfoFromGameData(ref info2, recordData);
			_saveSelectionInfos[info.SlotIndex].Value = info2;
		}

		public void LoadSlot(SaveSelectionInfo info)
		{
			if (IsSaveSlotExist(info.SlotIndex) && !_sceneBuilder.IsLoadAndBuilding)
			{
				_gameSave.Load(info.SlotIndex);
				_sceneBuilder.LoadAndBuildAsync("1F_Hall").Forget();
			}
		}

		public void DeleteSlot(SaveSelectionInfo info)
		{
			if (IsSaveSlotExist(info.SlotIndex))
			{
				PopupWindowSetting_MutiOptions popupWindowSetting_MutiOptions = new PopupWindowSetting_MutiOptions();
				popupWindowSetting_MutiOptions.Title = new LocalizedString("UI", "SaveSelectionMenu_DeleteSave_Title");
				popupWindowSetting_MutiOptions.Message = new LocalizedString("UI", "SaveSelectionMenu_DeleteSave_Message");
				popupWindowSetting_MutiOptions.ButtonSettings = new PopupWindowButtonSetting[2]
				{
					new PopupWindowButtonSetting(new LocalizedString("UI", "SaveSelectionMenu_DeleteSave_Delete"), () =>
					{
						_gameSave.Delete(info.SlotIndex, clearCurrentRecordData: false);
						SaveSelectionInfo value = info;
						value.ClearGameInfo();
						_saveSelectionInfos[info.SlotIndex].Value = value;
					}),
					new PopupWindowButtonSetting(new LocalizedString("UI", "Cancel"), null)
				};
				popupWindowSetting_MutiOptions.ButtonSettingOnCancel = 1;
				PopupWindowSetting_MutiOptions setting = popupWindowSetting_MutiOptions;
				_globalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			}
		}

		private bool IsSaveSlotExist(byte slotIndex)
		{
			return _gameSave.HasData(slotIndex);
		}

		private bool IsAutoSaveSlot(byte slotIndex)
		{
			return slotIndex == 0;
		}

		private string TranslateDateTimeToString(DateTime dateTime)
		{
			return dateTime.ToString(_localizationService.CurrentCultureInfo);
		}
	}
}
