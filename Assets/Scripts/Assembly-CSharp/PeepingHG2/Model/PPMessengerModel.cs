using System.Collections.Generic;
using PeepingHG2.Messenger;

namespace PeepingHG2.Model
{
	public class PPMessengerModel
	{
		public Dictionary<string, PPChatModel> ChatModels { get; private set; }

		public static PPMessengerModel Create(PPMessengerSettingsMeta meta)
		{
			return new PPMessengerModel(meta);
		}

		private PPMessengerModel(PPMessengerSettingsMeta meta)
		{
			ChatModels = new Dictionary<string, PPChatModel>();
			foreach (PPChatGroupMeta chatGroup in meta.ChatGroups)
			{
				if (!ChatModels.ContainsKey(chatGroup.GroupName))
				{
					ChatModels.Add(chatGroup.GroupName, new PPChatModel(chatGroup));
				}
			}
		}
	}
}
