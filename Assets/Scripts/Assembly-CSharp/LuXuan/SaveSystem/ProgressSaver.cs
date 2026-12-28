using System;
using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public class ProgressSaver : Saver<ProgressSaver.SavedData>
	{
		[Serializable]
		public struct SavedData : ISavedData
		{
			public Dictionary<string, ProgressData> Data;

			public SavedData(Dictionary<string, ProgressData> data)
			{
				Data = data;
			}

			public readonly bool IsEmpty()
			{
				return Data == null;
			}
		}

		private readonly IProgressSave _progressSave;

		public override string Key => "GameProgress";

		public ProgressSaver(IProgressSave progressSave)
		{
			_progressSave = progressSave;
		}

		public override SavedData RecordData()
		{
			return new SavedData(_progressSave.GetProgresses());
		}

		public override void ApplyData(SavedData data)
		{
			SavedData savedData = ((!ISavedData.IsNullOrEmpty(data)) ? data : new SavedData(new Dictionary<string, ProgressData>()));
			_progressSave.ClearProgress();
			foreach (KeyValuePair<string, ProgressData> datum in savedData.Data)
			{
				_progressSave.AddProgress(datum.Key, datum.Value);
			}
		}
	}
}
