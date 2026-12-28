using System.Collections.Generic;
using System.Linq;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	public class PPXPostUnit
	{
		public List<PPXPostUnit> Replies;

		public string Id { get; private set; }

		public string PosterId { get; private set; }

		public List<string> ConditionIds { get; private set; }

		public LocalizedString Content { get; private set; }

		public LocalizedString Photo { get; private set; }

		public string PhotoId { get; private set; }

		public int RetweetCount { get; private set; }

		public int LikeCount { get; private set; }

		public int Year { get; private set; }

		public int Month { get; private set; }

		public int Date { get; private set; }

		public string DateKeywordId { get; private set; }

		public bool IsLikedByPlayer { get; set; }

		public PPXPostUnit Parent { get; set; }

		public bool IsOriginalPost => Parent == null;

		public bool IsAnonymous => string.IsNullOrEmpty(PosterId);

		public bool IsNumericPoster
		{
			get
			{
				if (!string.IsNullOrEmpty(PosterId))
				{
					return PosterId.All(char.IsDigit);
				}
				return false;
			}
		}

		public PPXPostUnit(PPXPostUnitMeta meta)
		{
			Id = meta.Id;
			PosterId = meta.PosterId;
			ConditionIds = meta.ConditionIds;
			Content = new LocalizedString("X", meta.ContentKey);
			Photo = new LocalizedString("X_Photo", meta.PhotoKey);
			PhotoId = meta.PhotoId;
			RetweetCount = meta.RetweetCount;
			LikeCount = meta.LikeCount;
			Year = meta.Year;
			Month = meta.Month;
			Date = meta.Date;
			DateKeywordId = meta.DateKeywordId;
			Replies = new List<PPXPostUnit>();
			IsLikedByPlayer = false;
		}
	}
}
