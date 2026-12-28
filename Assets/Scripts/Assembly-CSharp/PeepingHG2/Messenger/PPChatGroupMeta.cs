using System;
using System.Collections.Generic;

namespace PeepingHG2.Messenger
{
	[Serializable]
	public class PPChatGroupMeta
	{
		public string GroupName;

		public List<string> Members;

		public string IconTableReference;

		public string IconEntryKey;

		public List<PPMsgUnitMeta> Messages;

		public PPChatGroupMeta(string groupName)
		{
			GroupName = groupName;
			Members = new List<string>();
			Messages = new List<PPMsgUnitMeta>();
		}
	}
}
