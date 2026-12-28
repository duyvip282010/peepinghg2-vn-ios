using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Messenger
{
	[CreateAssetMenu(fileName = "messenger_settings", menuName = "PeepingHG2/聊天室/聊天內容設定")]
	public class PPMessengerSettingsMeta : ScriptableObject
	{
		public string SheetId;

		public string Gid;

		public string MembersGid;

		public bool SyncedAsDemo;

		public List<PPChatGroupMeta> ChatGroups;

		public List<PPMessengerGalleryUnlock> GalleryUnlocks = new List<PPMessengerGalleryUnlock>();

		public string GetGalleryUnlockId(string messageKey)
		{
			if (string.IsNullOrEmpty(messageKey) || GalleryUnlocks == null)
			{
				return null;
			}
			foreach (PPMessengerGalleryUnlock galleryUnlock in GalleryUnlocks)
			{
				if (galleryUnlock != null && galleryUnlock.MessageKey == messageKey && !string.IsNullOrEmpty(galleryUnlock.GalleryId))
				{
					return galleryUnlock.GalleryId;
				}
			}
			return null;
		}
	}
}
