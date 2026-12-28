using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPPetCameraManager : PPMangerBase
	{
		private readonly PPPetCameraVideoDataMeta _data;

		private readonly HashSet<string> _watchedIds = new HashSet<string>();

		public bool HasUnwatchedVideos { get; private set; }

		public event PPSimpleEvent OnUnreadStatusChanged;

		public static PPPetCameraManager Create(PPPetCameraVideoDataMeta data)
		{
			return new PPPetCameraManager(data);
		}

		private PPPetCameraManager(PPPetCameraVideoDataMeta data)
		{
			_data = data;
			m_StoryManager.OnConditionIdChanged += RefreshUnreadStatus;
			m_KeywordManager.OnKeywordUpdated += RefreshUnreadStatus;
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			_watchedIds.Clear();
			if (data != null && data.WatchedPetCameraVideoIds != null)
			{
				foreach (string watchedPetCameraVideoId in data.WatchedPetCameraVideoIds)
				{
					if (!string.IsNullOrEmpty(watchedPetCameraVideoId))
					{
						_watchedIds.Add(watchedPetCameraVideoId);
					}
				}
			}
			RefreshUnreadStatus();
			finish?.Invoke();
		}

		public List<PPPetCameraVideoMeta> GetUnlockedVideos()
		{
			if (_data == null || _data.Videos == null)
			{
				return new List<PPPetCameraVideoMeta>();
			}
			return _data.Videos.Where(IsUnlocked).ToList();
		}

		public PPPetCameraVideoMeta TryGetVideo(string id)
		{
			if (_data == null || _data.Videos == null || string.IsNullOrEmpty(id))
			{
				return null;
			}
			return _data.Videos.FirstOrDefault((PPPetCameraVideoMeta v) => v != null && v.Id == id);
		}

		public bool IsUnlocked(PPPetCameraVideoMeta video)
		{
			if (video == null)
			{
				return false;
			}
			if (video.UnlockConditionIds != null)
			{
				foreach (string unlockConditionId in video.UnlockConditionIds)
				{
					if (!string.IsNullOrWhiteSpace(unlockConditionId) && !m_StoryManager.HasCompletedConditionId(unlockConditionId.Trim()))
					{
						return false;
					}
				}
			}
			if (video.RequiredKeywords != null)
			{
				foreach (PPKeywordId requiredKeyword in video.RequiredKeywords)
				{
					if (!PPKeywordId.IsNullOrEmpty(requiredKeyword) && !m_KeywordManager.HasCompletedKeyId(requiredKeyword.Id))
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsWatched(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				return _watchedIds.Contains(id);
			}
			return false;
		}

		public void MarkWatched(string id)
		{
			if (!string.IsNullOrEmpty(id) && _watchedIds.Add(id))
			{
				RefreshUnreadStatus();
			}
		}

		public List<string> GetWatchedIds()
		{
			return _watchedIds.ToList();
		}

		private void RefreshUnreadStatus()
		{
			bool flag = GetUnlockedVideos().Any((PPPetCameraVideoMeta v) => v != null && !_watchedIds.Contains(v.Id));
			if (flag != HasUnwatchedVideos)
			{
				HasUnwatchedVideos = flag;
				OnUnreadStatusChanged?.Invoke();
			}
		}
	}
}
