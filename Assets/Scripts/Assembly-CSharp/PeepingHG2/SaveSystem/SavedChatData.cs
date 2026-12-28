using System;
using System.Collections.Generic;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedChatData
	{
		public string GroupName;

		public int ReadIndex;

		public List<string> IgnoredOptionKeys = new List<string>();

		public List<string> DeletedMessageKeys = new List<string>();

		public List<string> SegmentUnlockOrder = new List<string>();
	}
}
