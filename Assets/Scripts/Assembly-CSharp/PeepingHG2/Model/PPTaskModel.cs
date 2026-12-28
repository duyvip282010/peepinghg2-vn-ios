using System.Collections.Generic;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	public class PPTaskModel
	{
		public string ID { get; private set; }

		public IReadOnlyList<string> NeedConditionIDs { get; private set; }

		public IReadOnlyList<string> NeedTaskIDs { get; private set; }

		public string KeyCaption { get; private set; }

		public LocalizedString TaskCaption { get; private set; }

		public LocalizedString TaskDescription { get; private set; }

		public LocalizedString TaskAnswer { get; private set; }

		public string AnswerKey { get; private set; }

		public bool IsStoryTask { get; private set; }

		public bool IsAnswerConditionId { get; private set; }

		public PPTaskAction ActionType { get; private set; }

		public int PerformanceAmount { get; private set; }

		public int GoldAmount { get; private set; }

		public string Priority { get; private set; }

		public bool IsOneTime { get; private set; }

		public static PPTaskModel Create(PPTaskMeta meta)
		{
			return new PPTaskModel(meta);
		}

		private PPTaskModel(PPTaskMeta meta)
		{
			ID = meta.Id;
			NeedConditionIDs = meta.NeedConditionIds ?? new List<string>();
			NeedTaskIDs = meta.NeedTaskIds ?? new List<string>();
			KeyCaption = meta.Key_Caption;
			TaskCaption = new LocalizedString("Tasks", meta.Key_Caption);
			TaskDescription = new LocalizedString("Tasks", meta.Key_Content);
			TaskAnswer = new LocalizedString("Keyword", meta.Key_Answer);
			AnswerKey = meta.Key_Answer;
			IsStoryTask = meta.Type == "劇情";
			IsAnswerConditionId = !string.IsNullOrEmpty(meta.Key_Answer) && !meta.Key_Answer.StartsWith("Key_");
			if (string.IsNullOrEmpty(meta.Action) || meta.Action == "關鍵字收集")
			{
				ActionType = PPTaskAction.KeywordCollection;
			}
			else if (meta.Action == "行動指示")
			{
				ActionType = PPTaskAction.ActionInstruction;
			}
			else if (meta.Action == "數字鍵盤")
			{
				ActionType = PPTaskAction.NumericKeypad;
			}
			else
			{
				ActionType = PPTaskAction.KeywordCollection;
			}
			PerformanceAmount = meta.Performance_Amount;
			GoldAmount = meta.Gold_Amount;
			Priority = meta.Priority;
			IsOneTime = !IsStoryTask && meta.IsOneTime;
		}
	}
}
