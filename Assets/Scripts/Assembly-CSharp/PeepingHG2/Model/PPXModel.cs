using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPXModel
	{
		public Dictionary<string, PPXCharacterTimelineModel> CharacterTimelines { get; private set; }

		public Dictionary<string, PPXCharacterProfileModel> Profiles { get; private set; }

		public static PPXModel Create(PPXSettingsMeta meta)
		{
			return new PPXModel(meta);
		}

		private PPXModel(PPXSettingsMeta meta)
		{
			CharacterTimelines = new Dictionary<string, PPXCharacterTimelineModel>();
			Profiles = new Dictionary<string, PPXCharacterProfileModel>();
			foreach (PPXCharacterProfileMeta characterProfile in meta.CharacterProfiles)
			{
				if (characterProfile != null && !string.IsNullOrEmpty(characterProfile.CharacterId))
				{
					Profiles[characterProfile.CharacterId] = new PPXCharacterProfileModel(characterProfile);
				}
			}
			foreach (PPXCharacterTimelineMeta characterTimeline in meta.CharacterTimelines)
			{
				if (characterTimeline == null || string.IsNullOrEmpty(characterTimeline.CharacterId.Id))
				{
					PPLog.Warning("[PPXModel] Skipping invalid character timeline meta.");
					continue;
				}
				PPXCharacterTimelineModel pPXCharacterTimelineModel = new PPXCharacterTimelineModel(characterTimeline.CharacterId.Id);
				if (Profiles.TryGetValue(pPXCharacterTimelineModel.CharacterId, out var value))
				{
					pPXCharacterTimelineModel.Profile = value;
				}
				CharacterTimelines.Add(pPXCharacterTimelineModel.CharacterId, pPXCharacterTimelineModel);
				BuildPostHierarchy(characterTimeline.Posts, pPXCharacterTimelineModel);
			}
		}

		private void BuildPostHierarchy(List<PPXPostUnitMeta> postMetas, PPXCharacterTimelineModel timelineModel)
		{
			Dictionary<string, PPXPostUnit> dictionary = new Dictionary<string, PPXPostUnit>();
			foreach (PPXPostUnitMeta postMeta in postMetas)
			{
				if (string.IsNullOrEmpty(postMeta.Id))
				{
					PPLog.Warning("[PPXModel] Post with empty ID found for character '" + timelineModel.CharacterId + "'. Skipping.");
					continue;
				}
				PPXPostUnit value = new PPXPostUnit(postMeta);
				dictionary[postMeta.Id] = value;
			}
			foreach (PPXPostUnitMeta postMeta2 in postMetas)
			{
				if (string.IsNullOrEmpty(postMeta2.Id))
				{
					continue;
				}
				PPXPostUnit pPXPostUnit = dictionary[postMeta2.Id];
				if (!string.IsNullOrEmpty(postMeta2.ParentId) && postMeta2.ParentId != "0")
				{
					if (dictionary.TryGetValue(postMeta2.ParentId, out var value2))
					{
						pPXPostUnit.Parent = value2;
						value2.Replies.Add(pPXPostUnit);
						continue;
					}
					PPLog.Warning("[PPXModel] Post '" + postMeta2.Id + "' for character '" + timelineModel.CharacterId + "' has parent '" + postMeta2.ParentId + "' but parent not found in lookup.");
				}
			}
			foreach (PPXPostUnit item in dictionary.Values.OrderByDescending((PPXPostUnit p) => p.Id))
			{
				if (item.IsOriginalPost)
				{
					SortRepliesRecursively(item);
					timelineModel.Threads.Add(new PPXPostThreadModel(item));
				}
			}
		}

		private void SortRepliesRecursively(PPXPostUnit post)
		{
			if (post.Replies == null || !post.Replies.Any())
			{
				return;
			}
			post.Replies = post.Replies.OrderBy((PPXPostUnit r) => r.Id).ToList();
			foreach (PPXPostUnit reply in post.Replies)
			{
				SortRepliesRecursively(reply);
			}
		}
	}
}
