using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPXPostUnitMeta
	{
		public string Id;

		public string ParentId;

		public string PosterId;

		public List<string> ConditionIds;

		public string ContentKey;

		public string PhotoKey;

		public string PhotoId;

		public int RetweetCount;

		public int LikeCount;

		public int Year;

		public int Month;

		public int Date;

		public string DateKeywordId;

		public PPXPostUnitMeta(PPXPostRawData rawData, int retweetCount, int likeCount)
		{
			Id = rawData.id;
			ParentId = rawData.parent_id;
			PosterId = rawData.poster_id?.Trim() ?? string.Empty;
			ConditionIds = rawData.condition_ids.ToTrimmedList();
			ContentKey = rawData.key_Content;
			PhotoKey = rawData.key_Photo;
			PhotoId = rawData.photo_id;
			RetweetCount = retweetCount;
			LikeCount = likeCount;
			Year = rawData.year;
			Month = rawData.month;
			Date = rawData.date;
			DateKeywordId = rawData.date_keyword_id?.Trim() ?? string.Empty;
		}
	}
}
