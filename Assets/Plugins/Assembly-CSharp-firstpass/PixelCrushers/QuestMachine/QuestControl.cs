using System;
using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestControl : MonoBehaviour
	{
		[Serializable]
		public class ConditionalEvent
		{
			[HelpBox("This component's TryConditionalEvent method checks a quest and required state. If Quest Node ID is non-blank, it also checks a specific node and state. If conditions are met, executes On Condition Met () event.", HelpBoxMessageType.None)]
			public StringField questID;

			public QuestState requiredQuestState;

			public StringField questNodeID;

			public QuestNodeState requiredQuestNodeState;

			public UnityEvent onConditionMet = new UnityEvent();
		}

		[Header("Quest")]
		[Tooltip("ID of quest to use in methods such as SetQuestState.")]
		[SerializeField]
		private StringField m_questID;

		[Tooltip("ID of quest node to use in methods such as SetQuestNodeState.")]
		[SerializeField]
		private StringField m_questNodeID;

		[Header("Quest Counter")]
		[Tooltip("Name of quest counter to use in methods such as IncrementQuestCounter.")]
		[SerializeField]
		private StringField m_counterName;

		[SerializeField]
		private ConditionalEvent m_conditionalEvent;

		public StringField questID
		{
			get
			{
				return m_questID;
			}
			set
			{
				m_questID = value;
			}
		}

		public StringField questNodeID
		{
			get
			{
				return m_questNodeID;
			}
			set
			{
				m_questNodeID = value;
			}
		}

		public StringField counterName
		{
			get
			{
				return m_counterName;
			}
			set
			{
				m_counterName = value;
			}
		}

		public ConditionalEvent conditionalEvent
		{
			get
			{
				return m_conditionalEvent;
			}
			set
			{
				m_conditionalEvent = value;
			}
		}

		public void SetQuestState(QuestState state)
		{
			Quest questInstance = QuestMachine.GetQuestInstance(questID);
			if (questInstance == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: Can't find quest with ID '" + questID?.ToString() + "' to set its state.", this);
				}
			}
			else
			{
				questInstance.SetState(state);
			}
		}

		public void SetQuestNodeState(QuestNodeState state)
		{
			Quest questInstance = QuestMachine.GetQuestInstance(questID);
			if (questInstance == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: Can't find quest with ID '" + questID?.ToString() + "' to set the state of node with ID '" + questNodeID?.ToString() + "'.", this);
				}
				return;
			}
			QuestNode node = questInstance.GetNode(questNodeID);
			if (node == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: Can't find node with ID '" + questNodeID?.ToString() + "' in quest '" + questID?.ToString() + "' to set its state.", this);
				}
			}
			else
			{
				node.SetState(state);
			}
		}

		public void SetQuestCounter(int value)
		{
			AdjustCounter(value, set: true);
		}

		public void IncrementQuestCounter(int value)
		{
			AdjustCounter(value, set: false);
		}

		private void AdjustCounter(int value, bool set)
		{
			Quest questInstance = QuestMachine.GetQuestInstance(questID);
			if (questInstance == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: Can't find quest with ID '" + questID?.ToString() + "' to adjust counter " + counterName?.ToString() + ".", this);
				}
				return;
			}
			QuestCounter counter = questInstance.GetCounter(counterName);
			if (counter == null)
			{
				if (QuestMachine.debug)
				{
					Debug.LogWarning("Quest Machine: Can't find counter " + counterName?.ToString() + " in quest '" + questID?.ToString() + "' to adjust its value.", this);
				}
			}
			else if (set)
			{
				counter.currentValue = value;
			}
			else
			{
				counter.currentValue += value;
			}
		}

		public void SendToMessageSystem(string message)
		{
			QuestMachineMessages.SendCompositeMessage(this, message);
		}

		public void ShowAlert(string text)
		{
			if (QuestMachine.defaultQuestAlertUI != null && !string.IsNullOrEmpty(text))
			{
				QuestMachine.defaultQuestAlertUI.ShowAlert(text);
			}
		}

		public void TryConditionalEvent()
		{
			if (IsConditionMet())
			{
				conditionalEvent.onConditionMet.Invoke();
			}
		}

		public bool IsConditionMet()
		{
			if (StringField.IsNullOrEmpty(conditionalEvent.questID))
			{
				return true;
			}
			if (QuestMachine.GetQuestState(conditionalEvent.questID) != conditionalEvent.requiredQuestState)
			{
				return false;
			}
			if (StringField.IsNullOrEmpty(conditionalEvent.questNodeID))
			{
				return true;
			}
			return QuestMachine.GetQuestNodeState(conditionalEvent.questID, conditionalEvent.questNodeID) == conditionalEvent.requiredQuestNodeState;
		}
	}
}
