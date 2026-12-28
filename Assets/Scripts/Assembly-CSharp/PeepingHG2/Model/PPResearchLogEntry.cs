using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPResearchLogEntry
	{
		[Tooltip("左側邊欄條目（分頁標籤）在 research_log table 的 key")]
		public string sidebarKey;

		[Tooltip("此條目底下的所有副標題")]
		public List<PPResearchLogTopic> topics = new List<PPResearchLogTopic>();
	}
}
