using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPChapterStoryModel
	{
		public string ChapterPartString => ChapterPartToString(Chapter, Part);

		public int Id { get; private set; }

		public int Chapter { get; private set; }

		public int Part { get; private set; }

		public Dictionary<string, PPEventStoryModel> EventStoryDic { get; private set; }

		public static PPChapterStoryModel Create(PPChapterStoryMeta meta)
		{
			return new PPChapterStoryModel(meta);
		}

		public static string ChapterPartToString(int chapter, int part)
		{
			return $"{chapter}-{part}";
		}

		private PPChapterStoryModel(PPChapterStoryMeta meta)
		{
			Id = meta.Id;
			Chapter = meta.Chapter;
			Part = meta.Part;
			EventStoryDic = new Dictionary<string, PPEventStoryModel>();
			foreach (PPEventStoryMeta eventStory in meta.EventStories)
			{
				EventStoryDic.Add(eventStory.EventId, PPEventStoryModel.Create(eventStory, this));
			}
		}
	}
}
