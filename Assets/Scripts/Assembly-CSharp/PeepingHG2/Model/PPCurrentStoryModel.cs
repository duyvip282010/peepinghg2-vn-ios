namespace PeepingHG2.Model
{
	public class PPCurrentStoryModel
	{
		public int Chapter { get; private set; }

		public int Part { get; private set; }

		public string EventId { get; private set; }

		public PPChapterStoryModel ChapterStoryModel { get; private set; }

		public PPEventStoryModel EventStoryModel { get; private set; }

		public static PPCurrentStoryModel Create()
		{
			return new PPCurrentStoryModel();
		}

		private PPCurrentStoryModel()
		{
			Chapter = 0;
			Part = 0;
			EventId = "0_001";
			ChapterStoryModel = null;
			EventStoryModel = null;
		}

		public void UpdateModel(PPEventStoryModel eventStoryModel)
		{
			EventStoryModel = eventStoryModel;
			ChapterStoryModel = eventStoryModel.ChapterStoryModel;
			EventId = eventStoryModel.EventId;
			Chapter = ChapterStoryModel.Chapter;
			Part = ChapterStoryModel.Part;
		}
	}
}
