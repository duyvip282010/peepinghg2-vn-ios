using System;
using System.Collections.Generic;
using PixelCrushers.QuestMachine;
using UnityEngine;

namespace LuXuan.Checker.Conditions
{
	[Serializable]
	[AddTypeMenu("Quest/CheckQuestState", 0)]
	public class CheckerCondition_CheckQuestState : ICheckerCondition
	{
		[Serializable]
		public class Checker
		{
			[Serializable]
			public class QuestInfo
			{
				[Tooltip("要檢查的接任務者的 ID。")]
				public string QuesterID = "";

				[Tooltip("要檢查的任務 ID。")]
				public string QuestID = "";

				[Tooltip("要檢查的任務狀態。")]
				public QuestState State;

				public bool CompareState(QuestState comparedState)
				{
					return State == comparedState;
				}
			}

			[Tooltip("邏輯閘檢查器。")]
			[SerializeField]
			private LogicGateChecker _logicGate;

			[Tooltip("要檢查的存檔。")]
			[SerializeField]
			private List<QuestInfo> _quests = new List<QuestInfo>();

			private readonly List<bool> _conditions = new List<bool>();

			public bool Check()
			{
				_conditions.Clear();
				for (int i = 0; i < _quests.Count; i++)
				{
					QuestInfo questInfo = _quests[i];
					QuestState questState = QuestMachine.GetQuestState(questInfo.QuestID, questInfo.QuesterID);
					_conditions.Add(questInfo.CompareState(questState));
				}
				return _logicGate.Check(_conditions);
			}
		}

		[Tooltip("需要這個檢查器的條件為 true 才會執行。")]
		[SerializeField]
		protected Checker _requiredChecker;

		[Tooltip("如果這個檢查器的條件為 true 則會阻擋執行，就算 requiredChecker 符合條件也不會執行。")]
		[SerializeField]
		protected Checker _blockedChecker;

		public bool Check()
		{
			if (_requiredChecker != null && !_requiredChecker.Check())
			{
				return false;
			}
			if (_blockedChecker != null && _blockedChecker.Check())
			{
				return false;
			}
			return true;
		}
	}
}
