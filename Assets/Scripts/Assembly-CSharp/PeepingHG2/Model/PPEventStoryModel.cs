using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPEventStoryModel
	{
		public string EventId { get; private set; }

		public Dictionary<string, List<PPStoryModel>> StoryModels { get; private set; }

		public bool HasAutoTriggerStory { get; private set; }

		public PPStoryModel AutoTriggerStoryModel { get; private set; }

		public PPChapterStoryModel ChapterStoryModel { get; private set; }

		public static PPEventStoryModel Create(PPEventStoryMeta meta, PPChapterStoryModel chapterStoryModel)
		{
			return new PPEventStoryModel(meta, chapterStoryModel);
		}

		private PPEventStoryModel(PPEventStoryMeta meta, PPChapterStoryModel chapterStoryModel)
		{
			EventId = meta.EventId;
			ChapterStoryModel = chapterStoryModel;
			StoryModels = new Dictionary<string, List<PPStoryModel>>();
			HasAutoTriggerStory = false;
			foreach (PPStoryMeta story in meta.Stories)
			{
				PPStoryModel pPStoryModel = PPStoryModel.Create(story, EventId);
				if (StoryModels.ContainsKey(story.TriggerId))
				{
					StoryModels[story.TriggerId].Add(pPStoryModel);
				}
				else
				{
					StoryModels.Add(story.TriggerId, new List<PPStoryModel> { pPStoryModel });
				}
				if (string.IsNullOrEmpty(story.TriggerId))
				{
					AutoTriggerStoryModel = pPStoryModel;
					HasAutoTriggerStory = true;
				}
			}
		}
	}
}
