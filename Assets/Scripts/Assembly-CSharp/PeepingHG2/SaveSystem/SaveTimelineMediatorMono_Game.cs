using LuXuan.SaveSystem;
using UnityEngine;

namespace PeepingHG2.SaveSystem
{
	public class SaveTimelineMediatorMono_Game : MonoBehaviour, ISaveTimelineMediator_Game
	{
		private SaveService_Game _gameSave;

		public bool IsSaving => _gameSave.IsSaving;

		public bool IsLoading => _gameSave.IsLoading;

		public void SetSaveService(SaveService_Game saveService)
		{
			_gameSave = saveService;
		}

		public bool HasData(byte slotNumber)
		{
			return _gameSave.HasData(slotNumber);
		}

		public bool HaveAnyData()
		{
			return _gameSave.HaveAnyData();
		}

		public SaveResult Save(byte slotNumber)
		{
			return _gameSave.Save(slotNumber);
		}

		public (LoadResult, SavedRecordData_Game) Load(byte slotNumber)
		{
			return _gameSave.Load(slotNumber);
		}
	}
}
