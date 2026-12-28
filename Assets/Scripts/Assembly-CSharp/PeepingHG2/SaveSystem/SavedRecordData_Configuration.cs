using LuXuan.SaveSystem;

namespace PeepingHG2.SaveSystem
{
	public class SavedRecordData_Configuration : SavedRecordData
	{
		public byte LastSavedGameSlot { get; set; }

		public SavedRecordData_Configuration()
		{
		}

		public SavedRecordData_Configuration(byte lastSavedGameSlot)
		{
			LastSavedGameSlot = lastSavedGameSlot;
		}
	}
}
