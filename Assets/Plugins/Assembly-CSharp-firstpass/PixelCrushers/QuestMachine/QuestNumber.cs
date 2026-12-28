using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestNumber
	{
		public enum ValueType
		{
			Literal = 0,
			CounterValue = 1,
			CounterMinValue = 2,
			CounterMaxValue = 3
		}

		[Tooltip("The source of this number's value.")]
		[SerializeField]
		private ValueType m_valueType;

		[Tooltip("Literal value.")]
		[SerializeField]
		private int m_literalValue;

		[Tooltip("A counter defined in the quest. Inspect the quest's main info to view/edit counters.")]
		[SerializeField]
		private int m_counterIndex;

		public ValueType valueType
		{
			get
			{
				return m_valueType;
			}
			set
			{
				m_valueType = value;
			}
		}

		public int literalValue
		{
			get
			{
				return m_literalValue;
			}
			set
			{
				m_literalValue = value;
			}
		}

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

		public int GetValue(Quest quest)
		{
			ValueType valueType = this.valueType;
			if ((uint)(valueType - 1) > 2u)
			{
				return literalValue;
			}
			if (quest == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Want to get value of counter at index " + counterIndex + " but quest is null.");
				}
				return 0;
			}
			QuestCounter counter = quest.GetCounter(counterIndex);
			if (counter == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: There is no counter at index " + counterIndex + "' in quest '" + quest.GetEditorName() + ".", quest);
				}
				return 0;
			}
			return this.valueType switch
			{
				ValueType.CounterMinValue => counter.minValue, 
				ValueType.CounterMaxValue => counter.maxValue, 
				_ => counter.currentValue, 
			};
		}

		public QuestNumber()
		{
		}

		public QuestNumber(int literalValue)
		{
			m_valueType = ValueType.Literal;
			m_literalValue = literalValue;
		}

		public QuestNumber(Quest quest, string counterName)
		{
			m_valueType = ValueType.CounterValue;
			m_counterIndex = ((quest != null) ? quest.GetCounterIndex(counterName) : (-1));
		}

		public QuestNumber(Quest quest, StringField counterName, ValueType valueType)
		{
			m_valueType = valueType;
			m_counterIndex = ((quest != null) ? quest.GetCounterIndex(counterName) : (-1));
		}

		public string GetEditorName(Quest quest)
		{
			if (valueType == ValueType.Literal)
			{
				return literalValue.ToString();
			}
			QuestCounter questCounter = ((quest != null) ? quest.GetCounter(counterIndex) : null);
			string text = ((questCounter != null) ? StringField.GetStringValue(questCounter.name) : ("counter #" + counterIndex));
			return valueType switch
			{
				ValueType.CounterMinValue => text + " Min Value", 
				ValueType.CounterMaxValue => text + " Max Value", 
				_ => text, 
			};
		}
	}
}
