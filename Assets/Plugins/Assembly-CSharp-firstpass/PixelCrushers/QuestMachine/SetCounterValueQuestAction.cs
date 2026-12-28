using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class SetCounterValueQuestAction : QuestAction
	{
		public enum Operation
		{
			SetToValue = 0,
			ModifyByValue = 1,
			Randomize = 2
		}

		[Tooltip("Index of counter to set.")]
		[SerializeField]
		private int m_counterIndex;

		[Tooltip("Set an absolute value or modify the current value?")]
		[SerializeField]
		private Operation m_operation;

		[Tooltip("Value to set the counter to, modify the counter by, or min value for Randomize.")]
		[SerializeField]
		private int m_operationValue;

		[Tooltip("Max value for Randomize.")]
		[SerializeField]
		private int m_maxValue;

		public int counterIndex
		{
			get
			{
				return m_counterIndex;
			}
			set
			{
				m_counterIndex = value;
			}
		}

		public Operation operation
		{
			get
			{
				return m_operation;
			}
			set
			{
				m_operation = value;
			}
		}

		public int operationValue
		{
			get
			{
				return m_operationValue;
			}
			set
			{
				m_operationValue = value;
			}
		}

		public int maxValue
		{
			get
			{
				return m_maxValue;
			}
			set
			{
				m_maxValue = value;
			}
		}

		public override string GetEditorName()
		{
			if (quest == null || quest.counterList == null || 0 > counterIndex || counterIndex >= quest.counterList.Count)
			{
				return "Set Counter";
			}
			StringField stringField = quest.counterList[counterIndex].name;
			return m_operation switch
			{
				Operation.SetToValue => "Set Counter: " + stringField?.ToString() + " = " + operationValue, 
				Operation.ModifyByValue => "Set Counter: " + stringField?.ToString() + " += " + operationValue, 
				Operation.Randomize => "Set Counter: " + stringField?.ToString() + " to random in [" + operationValue + "," + maxValue + "]", 
				_ => "Set Counter x", 
			};
		}

		public override void Execute()
		{
			if (quest == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: SetCounterQuestAction was passed a null quest.");
				}
				return;
			}
			QuestCounter counter = quest.GetCounter(counterIndex);
			if (counter == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: SetCounterQuestAction can't find a counter at index " + counterIndex + " in quest '" + quest.GetEditorName() + "'.");
				}
				return;
			}
			switch (m_operation)
			{
			case Operation.SetToValue:
				counter.SetValue(operationValue);
				break;
			case Operation.ModifyByValue:
				counter.SetValue(counter.currentValue + operationValue);
				break;
			case Operation.Randomize:
				counter.SetValue(Random.Range(operationValue, maxValue + 1));
				break;
			}
		}
	}
}
