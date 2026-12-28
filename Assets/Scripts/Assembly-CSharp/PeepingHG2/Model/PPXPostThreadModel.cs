using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPXPostThreadModel
	{
		public PPXPostUnit OriginalPost { get; private set; }

		public List<string> ConditionIds => OriginalPost.ConditionIds;

		public PPXPostThreadModel(PPXPostUnit originalPost)
		{
			OriginalPost = originalPost;
		}
	}
}
