using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public class SaverManagementUseCase : ISaverManagementUseCase
	{
		private readonly List<ISaver> _savers = new List<ISaver>();

		private readonly List<ISaver> _saverCaches = new List<ISaver>();

		private readonly ISavedDataSerializer _serializer;

		public SaverManagementUseCase(ISavedDataSerializer serializer)
		{
			_serializer = serializer;
		}

		public void RegisterSaver(ISaver saver)
		{
			if (saver != null && !_savers.Contains(saver))
			{
				_savers.Add(saver);
			}
		}

		public void UnregisterSaver(ISaver saver)
		{
			if (saver != null)
			{
				_savers.Remove(saver);
			}
		}

		public void RecordSaverData(ISaver saver, SavedRecordData recordData)
		{
			if (saver != null)
			{
				recordData.SetData(saver.Key, saver.RecordData(_serializer));
			}
		}

		public void RecordAllSaverData(SavedRecordData recordData)
		{
			if (_savers.Count <= 0)
			{
				return;
			}
			foreach (ISaver saver in _savers)
			{
				RecordSaverData(saver, recordData);
			}
		}

		public void ApplySaverData(ISaver saver, SavedRecordData recordData)
		{
			saver?.ApplyData(recordData.GetData(saver.Key), _serializer);
		}

		public void ApplyAllSaverData(SavedRecordData recordData)
		{
			foreach (ISaver saver in _savers)
			{
				ApplySaverData(saver, recordData);
			}
		}
	}
}
