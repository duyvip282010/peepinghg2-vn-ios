using LuXuan.SaveSystem;

namespace PeepingHG2.SaveSystem
{
	public interface ISaveTimelineMediator_Game
	{
		bool IsSaving { get; }

		bool IsLoading { get; }

		bool HasData(byte slotNumber);

		bool HaveAnyData();

		SaveResult Save(byte slotNumber);

		(LoadResult, SavedRecordData_Game) Load(byte slotNumber);
	}
}
