using System;
using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPTaskMeta
	{
		public string Id;

		public List<string> NeedConditionIds;

		public List<string> NeedTaskIds;

		public string Key_Caption;

		public string Key_Content;

		public string Key_Answer;

		public string Type;

		public string Action;

		public int Performance_Amount;

		public int Gold_Amount;

		public string Priority;

		public bool IsOneTime;

		public PPTaskMeta(PPTaskRawData rawData)
		{
			Id = rawData.id;
			NeedConditionIds = (from id in rawData.need_condition_ids.ToTrimmedList()
				where !string.IsNullOrWhiteSpace(id)
				select id).ToList();
			NeedTaskIds = (from id in rawData.need_task_ids.ToTrimmedList()
				where !string.IsNullOrWhiteSpace(id)
				select id).ToList();
			Key_Caption = rawData.key_caption;
			Key_Content = rawData.key_content;
			Key_Answer = rawData.key_answer;
			Type = rawData.type;
			Action = rawData.action;
			Performance_Amount = rawData.performance_amount;
			Gold_Amount = rawData.gold_amount;
			Priority = rawData.priority;
			IsOneTime = rawData.is_one_time;
		}
	}
}
