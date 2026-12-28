using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPResearchLogTopic
	{
		[Tooltip("副標題（標題欄按鈕）在 research_log table 的 key")]
		public string titleKey;

		[Tooltip("內容區在 research_log table 的 key")]
		public string contentKey;
	}
}
