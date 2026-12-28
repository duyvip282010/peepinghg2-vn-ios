using LuXuan.SaveSystem;

namespace PeepingHG2.SaveSystem
{
	public interface IProgressSaveTimelineMediator
	{
		void AddProgress(string ID, ProgressData data);

		void RemoveProgress(string ID);

		void SetProgress(string ID, ProgressData data);

		ProgressData GetProgress(string ID);

		bool ContainProgress(string ID);

		void ClearProgress();
	}
}
