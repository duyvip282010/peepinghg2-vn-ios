using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class TimerQuestCondition : QuestCondition, IQuestTimer
	{
		[Tooltip("Counter to track time left.")]
		[SerializeField]
		private int m_counterIndex;

		private QuestCounter m_counter;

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

		public override string GetEditorName()
		{
			QuestCounter questCounter = ((quest != null) ? quest.GetCounter(counterIndex) : null);
			if (questCounter == null)
			{
				return "Timer";
			}
			return "Timer: " + questCounter.name;
		}

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			m_counter = ((quest != null) ? quest.GetCounter(counterIndex) : null);
			QuestTimerManager.RegisterTimer(this);
		}

		public override void StopChecking()
		{
			base.StopChecking();
			QuestTimerManager.UnregisterTimer(this);
		}

		public void Tick()
		{
			if (m_counter == null)
			{
				return;
			}
			m_counter.currentValue--;
			if (m_counter.currentValue <= 0)
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: TimerQuestCondition '" + m_counter.name?.ToString() + "' timer ran out. Setting condition true.", quest);
				}
				SetTrue();
			}
		}
	}
}
