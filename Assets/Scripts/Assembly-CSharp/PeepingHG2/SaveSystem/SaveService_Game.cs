using System;
using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Variants;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PeepingHG2.SaveSystem
{
	public class SaveService_Game : SaveService_MultipleFile<SavedRecordData_Game>
	{
		private bool _hasRemovedPreReleaseSaves;

		public override string SaveType => "Game";

		public SaveService_Game(ISaveSettingProvider settingProvider)
			: base(settingProvider)
		{
		}

		protected override void PrepareSavedData(SavedRecordData_Game recordData)
		{
			recordData.SaveTime = DateTime.Now;
			recordData.SaveOnSceneName = SceneManager.GetActiveScene().name;
			recordData.SaveGameVersion = Application.version;
			base.PrepareSavedData(recordData);
		}

		protected override (LoadResult, SavedRecordData_Game) ValidateLoadedRecordData(byte slotNumber, LoadResult result, SavedRecordData_Game data)
		{
			if (result != LoadResult.Success || data == null || !data.IsPreReleaseSave())
			{
				return (result, data);
			}
			PPLog.Warning($"[SaveService_Game] 槽位 {slotNumber} 是 1.0 以前（Demo）的存檔（SaveGameVersion=\"{data.SaveGameVersion}\"），正式版不繼承，已刪除。");
			Delete(slotNumber, clearCurrentRecordData: false);
			_hasRemovedPreReleaseSaves = true;
			return (LoadResult.NotFound, null);
		}

		public bool ConsumeRemovedPreReleaseSaves()
		{
			bool hasRemovedPreReleaseSaves = _hasRemovedPreReleaseSaves;
			_hasRemovedPreReleaseSaves = false;
			return hasRemovedPreReleaseSaves;
		}

		public void LoadFromCache(byte slotNumber, SavedRecordData_Game data)
		{
			InvokeOnPrepareLoad(slotNumber);
			ApplyLoadedData(data, applySaverData: false);
			InvokeOnLoadFinished(slotNumber, LoadResult.Success, data);
		}
	}
}
