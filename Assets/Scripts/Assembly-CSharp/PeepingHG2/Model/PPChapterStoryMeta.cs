using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPChapterStoryMeta
	{
		public int Id;

		public int Chapter;

		public int Part;

		public List<PPEventStoryMeta> EventStories;

		public PPChapterStoryMeta(int id, int chapter, int part)
		{
			Id = id;
			Chapter = chapter;
			Part = part;
			EventStories = new List<PPEventStoryMeta>();
		}
	}
}
