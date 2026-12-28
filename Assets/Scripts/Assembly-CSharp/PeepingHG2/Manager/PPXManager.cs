using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace PeepingHG2.Manager
{
	public class PPXManager : PPMangerBase
	{
		private SocialMediaPhotoDataModel _photoDataModel;

		private readonly HashSet<string> _subscribedWebpageIds = new HashSet<string>();

		private readonly HashSet<string> _likedWebpagePostIds = new HashSet<string>();

		private PPXSettingsMeta _meta;

		public PPXModel XModel { get; private set; }

		public LocalizedString AnonymousDisplayName => _meta.AnonymousDisplayName;

		public Sprite AnonymousAvatar => _meta.AnonymousAvatar;

		public event PPSimpleEvent OnPostLikeUpdated;

		public event PPSimpleEvent OnFollowUpdated;

		public LocalizedString GetNumericUserDisplayName(string posterId)
		{
			LocalizedString numericUserDisplayName = _meta.NumericUserDisplayName;
			LocalizedString localizedString = new LocalizedString(numericUserDisplayName.TableReference, numericUserDisplayName.TableEntryReference);
			localizedString.Arguments = new object[1] { posterId };
			return localizedString;
		}

		public LocalizedString GetSocialMediaEntryName(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			StringTable table = LocalizationSettings.StringDatabase.GetTable("X");
			if (table == null || table.SharedData.GetEntry(key) == null)
			{
				return null;
			}
			return new LocalizedString("X", key);
		}

		public static PPXManager Create(PPXSettingsMeta meta, SocialMediaPhotoDataMeta photoLibrary)
		{
			SocialMediaPhotoDataModel photoModel = SocialMediaPhotoDataModel.Create(photoLibrary);
			return new PPXManager(meta, photoModel);
		}

		private PPXManager(PPXSettingsMeta meta, SocialMediaPhotoDataModel photoModel)
		{
			_meta = meta;
			XModel = PPXModel.Create(meta);
			_photoDataModel = photoModel;
			RefreshAllTimelines();
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			if (m_StoryManager != null)
			{
				m_StoryManager.OnConditionIdChanged -= HandleOnStoryEventChanged;
				m_StoryManager.OnConditionIdChanged += HandleOnStoryEventChanged;
			}
			RefreshAllTimelines();
			ResetAllLikes();
			if (data != null && data.LikedPostsByTimeline != null)
			{
				foreach (KeyValuePair<string, List<string>> item in data.LikedPostsByTimeline)
				{
					string key = item.Key;
					List<string> value = item.Value;
					if (!XModel.CharacterTimelines.TryGetValue(key, out var value2))
					{
						continue;
					}
					HashSet<string> likedSet = new HashSet<string>(value);
					foreach (PPXPostThreadModel thread in value2.Threads)
					{
						ApplyLikeStatusRecursively(thread.OriginalPost, likedSet);
					}
				}
			}
			ResetAllFollows();
			if (data != null && data.FollowedCharacterIds != null)
			{
				foreach (string followedCharacterId in data.FollowedCharacterIds)
				{
					if (XModel.Profiles.TryGetValue(followedCharacterId, out var value3))
					{
						value3.IsFollowedByPlayer = true;
					}
				}
			}
			_subscribedWebpageIds.Clear();
			if (data != null && data.SubscribedWebpageIds != null)
			{
				foreach (string subscribedWebpageId in data.SubscribedWebpageIds)
				{
					if (!string.IsNullOrEmpty(subscribedWebpageId))
					{
						_subscribedWebpageIds.Add(subscribedWebpageId);
					}
				}
			}
			_likedWebpagePostIds.Clear();
			if (data != null && data.LikedWebpagePostIds != null)
			{
				foreach (string likedWebpagePostId in data.LikedWebpagePostIds)
				{
					if (!string.IsNullOrEmpty(likedWebpagePostId))
					{
						_likedWebpagePostIds.Add(likedWebpagePostId);
					}
				}
			}
			base.Reload(data, finish);
		}

		public void Dispose()
		{
			if (m_StoryManager != null)
			{
				m_StoryManager.OnConditionIdChanged -= HandleOnStoryEventChanged;
			}
		}

		public PPXCharacterTimelineModel GetTimeline(string characterId)
		{
			if (string.IsNullOrEmpty(characterId))
			{
				return null;
			}
			if (XModel.CharacterTimelines.TryGetValue(characterId, out var value))
			{
				return value;
			}
			return null;
		}

		public PPXCharacterProfileModel GetProfile(string characterId)
		{
			if (string.IsNullOrEmpty(characterId))
			{
				return null;
			}
			if (XModel.Profiles.TryGetValue(characterId, out var value))
			{
				return value;
			}
			return null;
		}

		public Sprite GetPostPhoto(string photoId)
		{
			if (_photoDataModel == null)
			{
				return null;
			}
			return _photoDataModel.GetPhoto(photoId);
		}

		public string GetPostPhotoKeywordId(string photoId)
		{
			if (_photoDataModel == null)
			{
				return null;
			}
			return _photoDataModel.GetKeywordId(photoId);
		}

		public void ToggleLike(PPXPostUnit post)
		{
			if (post != null)
			{
				post.IsLikedByPlayer = !post.IsLikedByPlayer;
				OnPostLikeUpdated?.Invoke();
			}
		}

		public void SetFollowStatus(PPXCharacterProfileModel profile, bool isFollowed)
		{
			if (profile != null)
			{
				profile.IsFollowedByPlayer = isFollowed;
				OnFollowUpdated?.Invoke();
			}
		}

		public Dictionary<string, List<string>> GetLikedPostsByTimeline()
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (KeyValuePair<string, PPXCharacterTimelineModel> characterTimeline in XModel.CharacterTimelines)
			{
				string key = characterTimeline.Key;
				PPXCharacterTimelineModel value = characterTimeline.Value;
				List<string> list = new List<string>();
				foreach (PPXPostThreadModel thread in value.Threads)
				{
					CollectLikedIdsRecursively(thread.OriginalPost, list);
				}
				if (list.Count > 0)
				{
					dictionary.Add(key, list);
				}
			}
			return dictionary;
		}

		public List<string> GetFollowedCharacters()
		{
			return (from p in XModel.Profiles.Values
				where p.IsFollowedByPlayer
				select p.CharacterId).ToList();
		}

		public bool IsWebpageSubscribed(string webpageId)
		{
			if (!string.IsNullOrEmpty(webpageId))
			{
				return _subscribedWebpageIds.Contains(webpageId);
			}
			return false;
		}

		public void SetWebpageSubscribed(string webpageId, bool isSubscribed)
		{
			if (!string.IsNullOrEmpty(webpageId) && (isSubscribed ? _subscribedWebpageIds.Add(webpageId) : _subscribedWebpageIds.Remove(webpageId)))
			{
				OnFollowUpdated?.Invoke();
			}
		}

		public List<string> GetSubscribedWebpageIds()
		{
			return _subscribedWebpageIds.ToList();
		}

		public bool IsWebpagePostLiked(string postId)
		{
			if (!string.IsNullOrEmpty(postId))
			{
				return _likedWebpagePostIds.Contains(postId);
			}
			return false;
		}

		public void SetWebpagePostLiked(string postId, bool isLiked)
		{
			if (!string.IsNullOrEmpty(postId) && (isLiked ? _likedWebpagePostIds.Add(postId) : _likedWebpagePostIds.Remove(postId)))
			{
				OnPostLikeUpdated?.Invoke();
			}
		}

		public List<string> GetLikedWebpagePostIds()
		{
			return _likedWebpagePostIds.ToList();
		}

		private void ResetAllLikes()
		{
			foreach (PPXCharacterTimelineModel value in XModel.CharacterTimelines.Values)
			{
				foreach (PPXPostThreadModel thread in value.Threads)
				{
					ResetLikeRecursively(thread.OriginalPost);
				}
			}
		}

		private void ResetAllFollows()
		{
			foreach (PPXCharacterProfileModel value in XModel.Profiles.Values)
			{
				value.IsFollowedByPlayer = false;
			}
		}

		private void ResetLikeRecursively(PPXPostUnit post)
		{
			post.IsLikedByPlayer = false;
			foreach (PPXPostUnit reply in post.Replies)
			{
				ResetLikeRecursively(reply);
			}
		}

		private void ApplyLikeStatusRecursively(PPXPostUnit post, HashSet<string> likedSet)
		{
			if (likedSet.Contains(post.Id))
			{
				post.IsLikedByPlayer = true;
			}
			foreach (PPXPostUnit reply in post.Replies)
			{
				ApplyLikeStatusRecursively(reply, likedSet);
			}
		}

		private void CollectLikedIdsRecursively(PPXPostUnit post, List<string> list)
		{
			if (post.IsLikedByPlayer)
			{
				list.Add(post.Id);
			}
			foreach (PPXPostUnit reply in post.Replies)
			{
				CollectLikedIdsRecursively(reply, list);
			}
		}

		private void HandleOnStoryEventChanged()
		{
			RefreshAllTimelines();
		}

		public void RefreshAllTimelines()
		{
			foreach (PPXCharacterTimelineModel value in XModel.CharacterTimelines.Values)
			{
				UpdateTimelineUnlockStatus(value);
			}
		}

		private void UpdateTimelineUnlockStatus(PPXCharacterTimelineModel timeline)
		{
			List<PPXPostThreadModel> unlockedThreads = timeline.Threads.Where((PPXPostThreadModel t) => m_StoryManager.AreAllConditionsMet(t.ConditionIds)).ToList();
			timeline.SetUnlockedThreads(unlockedThreads);
		}
	}
}
