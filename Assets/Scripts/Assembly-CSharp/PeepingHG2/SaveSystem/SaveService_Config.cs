using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Variants;

namespace PeepingHG2.SaveSystem
{
	public class SaveService_Config : SaveService_SingleFile<SavedRecordData_Configuration>
	{
		private readonly SaveService_Game _gameSaveService;

		public override string SaveType => "Config";

		public SaveService_Config(ISaveSettingProvider settingProvider, SaveService_Game gameSaveService)
			: base(settingProvider)
		{
			_gameSaveService = gameSaveService;
			_gameSaveService.OnSaveFinished += OnGameSaveFinished;
			_gameSaveService.OnLoadFinished += OnGameLoadFinished;
			LoadConfig();
		}

		private void LoadConfig()
		{
			if (!HasData())
			{
				Save();
			}
			Load();
		}

		public override void Dispose()
		{
			base.Dispose();
			_gameSaveService.OnSaveFinished -= OnGameSaveFinished;
			_gameSaveService.OnLoadFinished -= OnGameLoadFinished;
		}

		private void OnGameSaveFinished(byte slotNumber, SaveResult result, SavedRecordData_Game data)
		{
			if (result == SaveResult.Success)
			{
				SetLastSavedGameSlot(slotNumber);
				Save();
			}
		}

		private void OnGameLoadFinished(byte slotNumber, LoadResult result, SavedRecordData_Game data)
		{
			if (result == LoadResult.Success)
			{
				SetLastSavedGameSlot(slotNumber);
				Save();
			}
		}

		public void SetLastSavedGameSlot(byte lastSavedGameSlot)
		{
			GetRecordData().LastSavedGameSlot = lastSavedGameSlot;
		}
	}
}
