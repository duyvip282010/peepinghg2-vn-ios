using System;

namespace PeepingHG2.SaveSelection
{
	public interface ISaveSelection : IDisposable
	{
		int TotalSaveSlot { get; }

		IDisposable SubscribeSaveSelectionInfo(byte slotIndex, Action<SaveSelectionInfo> onNext);

		void SaveSlot(SaveSelectionInfo info);

		void LoadSlot(SaveSelectionInfo info);

		void DeleteSlot(SaveSelectionInfo info);
	}
}
