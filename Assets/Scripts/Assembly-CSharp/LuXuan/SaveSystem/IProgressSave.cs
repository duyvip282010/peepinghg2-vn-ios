using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public interface IProgressSave
	{
		void AddProgress(string ID, ProgressData data);

		void RemoveProgress(string ID);

		void SetProgress(string ID, ProgressData data);

		ProgressData GetProgress(string ID);

		Dictionary<string, ProgressData> GetProgresses();

		bool ContainProgress(string ID);

		void ClearProgress();
	}
}
