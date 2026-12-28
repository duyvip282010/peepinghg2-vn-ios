using UnityEngine.Localization;

namespace PeepingHG2.SaveSelection
{
	public struct SaveSelectionInfo
	{
		public struct GameDataInfo
		{
			public string PlayerNameText;

			public string SaveTimeText;

			public string OwnMoneyText;

			public LocalizedString JobTitleText;

			public readonly bool IsEmpty
			{
				get
				{
					if (string.IsNullOrEmpty(PlayerNameText) && string.IsNullOrEmpty(SaveTimeText) && string.IsNullOrEmpty(OwnMoneyText))
					{
						return JobTitleText == null;
					}
					return false;
				}
			}
		}

		public byte SlotIndex;

		public string SlotIndexText;

		public bool IsAutoSaveSlot;

		public LocalizedString EmptyText;

		public GameDataInfo GameInfo;

		public SaveSelectionInfo(byte slotIndex, string slotIndexText, bool isAutoSaveSlot, LocalizedString emptyText, GameDataInfo gameInfo)
		{
			SlotIndex = slotIndex;
			SlotIndexText = slotIndexText;
			EmptyText = emptyText;
			IsAutoSaveSlot = isAutoSaveSlot;
			GameInfo = gameInfo;
		}

		public void ClearGameInfo()
		{
			GameInfo = default;
		}
	}
}
