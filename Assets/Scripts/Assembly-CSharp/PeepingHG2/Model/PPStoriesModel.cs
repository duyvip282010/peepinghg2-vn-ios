using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPStoriesModel
	{
		public string Gid;

		public Dictionary<string, PPChapterStoryModel> ChapterStoryDic;

		public Dictionary<string, PPEventStoryModel> EventStoryDic;

		public static PPStoriesModel Create(PPStoriesMeta meta)
		{
			return new PPStoriesModel(meta);
		}

		private PPStoriesModel(PPStoriesMeta meta)
		{
			Gid = meta.name;
			ChapterStoryDic = new Dictionary<string, PPChapterStoryModel>();
			EventStoryDic = new Dictionary<string, PPEventStoryModel>();
			foreach (PPChapterStoryMeta chapterStory in meta.ChapterStories)
			{
				PPChapterStoryModel pPChapterStoryModel = PPChapterStoryModel.Create(chapterStory);
				ChapterStoryDic.Add(pPChapterStoryModel.ChapterPartString, pPChapterStoryModel);
				foreach (KeyValuePair<string, PPEventStoryModel> item in pPChapterStoryModel.EventStoryDic)
				{
					EventStoryDic.Add(item.Key, item.Value);
				}
			}
		}
	}
}
