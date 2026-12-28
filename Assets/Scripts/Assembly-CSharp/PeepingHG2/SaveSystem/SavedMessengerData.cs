using System;
using System.Collections.Generic;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedMessengerData
	{
		public string DisplayName;

		public string StatusMessage;

		public string PortraitId;

		public List<SavedChatData> Chats = new List<SavedChatData>();

		public List<string> ChatNames = new List<string>();

		public List<List<string>> SelectedOptionKeys = new List<List<string>>();
	}
}
