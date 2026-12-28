using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPMonitorContentIndex : ScriptableObject
	{
		[Serializable]
		public class StoryEntry
		{
			public string StoryId;

			public List<string> KeywordIds = new List<string>();
		}

		[Serializable]
		public class BubbleEntry
		{
			public string ActorId;

			public string State;

			public string ConfigName;

			public List<string> MonitorIds = new List<string>();

			public List<string> KeywordIds = new List<string>();
		}

		public List<StoryEntry> Stories = new List<StoryEntry>();

		public List<BubbleEntry> Bubbles = new List<BubbleEntry>();

		[NonSerialized]
		private Dictionary<string, List<string>> m_StoryKeywordDic;

		private static readonly List<string> s_Empty = new List<string>();

		public IReadOnlyList<string> GetStoryKeywordIds(string storyId)
		{
			if (m_StoryKeywordDic == null)
			{
				m_StoryKeywordDic = new Dictionary<string, List<string>>();
				foreach (StoryEntry story in Stories)
				{
					if (story != null && !string.IsNullOrEmpty(story.StoryId))
					{
						m_StoryKeywordDic[story.StoryId] = story.KeywordIds ?? s_Empty;
					}
				}
			}
			if (string.IsNullOrEmpty(storyId))
			{
				return s_Empty;
			}
			if (!m_StoryKeywordDic.TryGetValue(storyId, out var value))
			{
				return s_Empty;
			}
			return value;
		}

		private void OnValidate()
		{
			m_StoryKeywordDic = null;
		}
	}
}
