using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestStateQuestCondition : QuestCondition, IMessageHandler
	{
		[Tooltip("Quest to monitor. If set, this takes priority over Required Quest ID. If neither is set, uses this quest.")]
		[SerializeField]
		private Quest m_requiredQuest;

		[Tooltip("ID of quest to monitor. Used if Required Quest is unassigned. If neither is set, uses this quest.")]
		[SerializeField]
		private StringField m_requiredQuestID;

		[Tooltip("Quest must not be the required state.")]
		[SerializeField]
		private bool m_isNot;

		[Tooltip("Required quest state.")]
		[SerializeField]
		private QuestState m_requiredState;

		public Quest requiredQuest
		{
			get
			{
				return m_requiredQuest;
			}
			set
			{
				m_requiredQuest = value;
			}
		}

		public StringField requiredQuestID
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_requiredQuestID) || !(quest != null))
				{
					return m_requiredQuestID;
				}
				return quest.id;
			}
			set
			{
				m_requiredQuestID = value;
			}
		}

		public bool isNot
		{
			get
			{
				return m_isNot;
			}
			set
			{
				m_isNot = value;
			}
		}

		public StringField questIDToCheck
		{
			get
			{
				if (!(requiredQuest != null))
				{
					return requiredQuestID;
				}
				return requiredQuest.id;
			}
		}

		public QuestState requiredState
		{
			get
			{
				return m_requiredState;
			}
			set
			{
				m_requiredState = value;
			}
		}

		public override string GetEditorName()
		{
			if (!(requiredQuest != null))
			{
				if (!StringField.IsNullOrEmpty(m_requiredQuestID))
				{
					return "Quest State: " + m_requiredQuestID.value + (isNot ? " != " : " == ") + requiredState;
				}
				return "Quest State: " + (isNot ? "!= " : "== ") + requiredState;
			}
			return "Quest State: " + requiredQuest.id?.ToString() + (isNot ? " != " : " == ") + requiredState;
		}

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			if (IsConditionTrue(QuestMachine.GetQuestState(questIDToCheck)))
			{
				SetTrue();
			}
			else
			{
				MessageSystem.AddListener(this, "Quest State Changed", questIDToCheck.value);
			}
		}

		public override void StopChecking()
		{
			base.StopChecking();
			MessageSystem.RemoveListener(this);
		}

		void IMessageHandler.OnMessage(MessageArgs messageArgs)
		{
			if (!isChecking || messageArgs.values == null || messageArgs.values.Length < 2 || (requiredQuest == null && requiredQuestID == null))
			{
				return;
			}
			string parameter = messageArgs.parameter;
			if (object.Equals(questIDToCheck, parameter) && string.IsNullOrEmpty(QuestMachineMessages.ArgToString(messageArgs.values[0])))
			{
				object obj = messageArgs.values[1];
				QuestState state = ((obj != null && obj.GetType() == typeof(QuestState)) ? ((QuestState)obj) : QuestState.WaitingToStart);
				if (IsConditionTrue(state))
				{
					SetTrue();
				}
			}
		}

		protected bool IsConditionTrue(QuestState state)
		{
			if (!isNot)
			{
				return state == requiredState;
			}
			return state != requiredState;
		}

		public override bool Recheck()
		{
			alreadyTrue = IsConditionTrue(QuestMachine.GetQuestState(questIDToCheck));
			return alreadyTrue;
		}
	}
}
