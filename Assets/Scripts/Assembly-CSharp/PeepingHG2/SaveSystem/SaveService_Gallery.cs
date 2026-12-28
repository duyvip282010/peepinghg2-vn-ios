using System;
using System.Collections.Generic;
using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Variants;

namespace PeepingHG2.SaveSystem
{
	public class SaveService_Gallery : SaveService_SingleFile<SavedRecordData_Gallery>
	{
		public override string SaveType => "Gallery";

		public event Action OnGalleryUpdated;

		public SaveService_Gallery(ISaveSettingProvider settingProvider)
			: base(settingProvider)
		{
			if (HasData())
			{
				Load();
			}
		}

		public bool IsUnlocked(string galleryId)
		{
			return GetRecordData().UnlockedGalleryIds.Contains(galleryId);
		}

		public bool IsNew(string galleryId)
		{
			SavedRecordData_Gallery recordData = GetRecordData();
			if (recordData.UnlockedGalleryIds.Contains(galleryId))
			{
				return !recordData.ViewedGalleryIds.Contains(galleryId);
			}
			return false;
		}

		public bool HasAnyNew()
		{
			SavedRecordData_Gallery recordData = GetRecordData();
			foreach (string unlockedGalleryId in recordData.UnlockedGalleryIds)
			{
				if (!recordData.ViewedGalleryIds.Contains(unlockedGalleryId))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAnyNewIn(IEnumerable<string> galleryIds)
		{
			if (galleryIds == null)
			{
				return false;
			}
			SavedRecordData_Gallery recordData = GetRecordData();
			foreach (string galleryId in galleryIds)
			{
				if (recordData.UnlockedGalleryIds.Contains(galleryId) && !recordData.ViewedGalleryIds.Contains(galleryId))
				{
					return true;
				}
			}
			return false;
		}

		public void UnlockGallery(string galleryId)
		{
			SavedRecordData_Gallery recordData = GetRecordData();
			if (!recordData.UnlockedGalleryIds.Contains(galleryId))
			{
				recordData.UnlockedGalleryIds.Add(galleryId);
				Save();
				OnGalleryUpdated?.Invoke();
			}
		}

		public void UnlockGalleries(IEnumerable<string> galleryIds)
		{
			if (galleryIds == null)
			{
				return;
			}
			SavedRecordData_Gallery recordData = GetRecordData();
			bool flag = false;
			foreach (string galleryId in galleryIds)
			{
				if (!string.IsNullOrEmpty(galleryId) && !recordData.UnlockedGalleryIds.Contains(galleryId))
				{
					recordData.UnlockedGalleryIds.Add(galleryId);
					flag = true;
				}
			}
			if (flag)
			{
				Save();
				OnGalleryUpdated?.Invoke();
			}
		}

		public void LockGallery(string galleryId)
		{
			if (!string.IsNullOrEmpty(galleryId))
			{
				SavedRecordData_Gallery recordData = GetRecordData();
				if (recordData.UnlockedGalleryIds.Remove(galleryId) | recordData.ViewedGalleryIds.Remove(galleryId))
				{
					Save();
					OnGalleryUpdated?.Invoke();
				}
			}
		}

		public void LockAllGalleries()
		{
			SavedRecordData_Gallery recordData = GetRecordData();
			if (recordData.UnlockedGalleryIds.Count != 0 || recordData.ViewedGalleryIds.Count != 0)
			{
				recordData.UnlockedGalleryIds.Clear();
				recordData.ViewedGalleryIds.Clear();
				Save();
				OnGalleryUpdated?.Invoke();
			}
		}

		public void MarkAsViewed(string galleryId)
		{
			SavedRecordData_Gallery recordData = GetRecordData();
			if (!recordData.ViewedGalleryIds.Contains(galleryId))
			{
				recordData.ViewedGalleryIds.Add(galleryId);
				Save();
				OnGalleryUpdated?.Invoke();
			}
		}
	}
}
