using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestConditionSetProxy
	{
		public QuestConditionProxy[] conds;

		public ConditionCountMode mode;

		public int min;

		public int numTrue;

		public QuestConditionSetProxy()
		{
		}

		public QuestConditionSetProxy(QuestConditionSet conditionSet)
		{
			CopyFrom(conditionSet);
		}

		public void CopyFrom(QuestConditionSet conditionSet)
		{
			if (conditionSet == null)
			{
				Debug.LogWarning("Quest Machine: QuestConditionSetProxy.CopyFrom source is null.");
				return;
			}
			conds = QuestConditionProxy.NewArray(conditionSet.conditionList);
			mode = conditionSet.conditionCountMode;
			min = conditionSet.minConditionCount;
			numTrue = conditionSet.numTrueConditions;
		}

		public void CopyTo(QuestConditionSet conditionSet)
		{
			if (conditionSet == null)
			{
				Debug.LogWarning("Quest Machine: QuestConditionSetProxy.CopyTo destination is null.");
				return;
			}
			conditionSet.conditionList = QuestConditionProxy.CreateList(conds);
			conditionSet.conditionCountMode = mode;
			conditionSet.minConditionCount = min;
			conditionSet.numTrueConditions = numTrue;
		}

		public QuestConditionSet CreateConditionSet()
		{
			QuestConditionSet questConditionSet = new QuestConditionSet();
			CopyTo(questConditionSet);
			return questConditionSet;
		}
	}
}
