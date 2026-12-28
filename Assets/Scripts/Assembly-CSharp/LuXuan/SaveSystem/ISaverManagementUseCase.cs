namespace LuXuan.SaveSystem
{
	public interface ISaverManagementUseCase
	{
		void RegisterSaver(ISaver saver);

		void UnregisterSaver(ISaver saver);

		void RecordSaverData(ISaver saver, SavedRecordData recordData);

		void RecordAllSaverData(SavedRecordData recordData);

		void ApplySaverData(ISaver saver, SavedRecordData recordData);

		void ApplyAllSaverData(SavedRecordData recordData);
	}
}
