using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestNodeStateQuestCondition : QuestCondition, IMessageHandler
	{
		[Tooltip("Quest to monitor. If set, this takes priority over Required Quest ID. If neither is set, uses this quest.")]
		[SerializeField]
		private Quest m_requiredQuest;

		[Tooltip("ID of quest to monitor. Used if Required Quest is unassigned. If neither is set, uses this quest.")]
		[SerializeField]
		private StringField m_requiredQuestID;

		[Tooltip("ID of quest node to monitor. Leave blank to monitor this quest node. If neither is set, uses this quest.")]
		[SerializeField]
		private StringField m_requiredQuestNodeID;

		[Tooltip("Quest must not be the required state.")]
		[SerializeField]
		private bool m_isNot;

		[Tooltip("Required quest node state.")]
		[SerializeField]
		private QuestNodeState m_requiredState;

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

		public StringField requiredQuestNodeID
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_requiredQuestNodeID) || questNode == null)
				{
					return m_requiredQuestNodeID;
				}
				return questNode.id;
			}
			set
			{
				m_requiredQuestNodeID = value;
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

		public QuestNodeState requiredState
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

		public override string GetEditorName()
		{
			if (requiredQuest != null)
			{
				if (!StringField.IsNullOrEmpty(requiredQuestNodeID))
				{
					return "Quest Node State: Quest '" + requiredQuest.id?.ToString() + "' Node '" + requiredQuestNodeID?.ToString() + "' " + (isNot ? "!= " : "== ") + requiredState;
				}
				return "Quest Node State: Quest '" + requiredQuest.id?.ToString() + "' Node (unspecified) " + (isNot ? "!= " : "== ") + requiredState;
			}
			if (!StringField.IsNullOrEmpty(m_requiredQuestID))
			{
				if (!StringField.IsNullOrEmpty(requiredQuestNodeID))
				{
					return "Quest Node State: Quest '" + m_requiredQuestID?.ToString() + "' Node '" + requiredQuestNodeID?.ToString() + "' " + (isNot ? "!= " : "== ") + requiredState;
				}
				return "Quest Node State: Quest '" + m_requiredQuestID?.ToString() + "' Node (unspecified) " + (isNot ? "!= " : "== ") + requiredState;
			}
			if (!StringField.IsNullOrEmpty(requiredQuestNodeID))
			{
				return "Quest Node State: Quest Node '" + requiredQuestNodeID?.ToString() + "' " + (isNot ? "!= " : "== ") + requiredState;
			}
			return "Quest Node State: Quest Node (unspecified) " + (isNot ? "!= " : "== ") + requiredState;
		}

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			if (!(requiredQuestID == null))
			{
				if (IsConditionTrue(QuestMachine.GetQuestNodeState(questIDToCheck, requiredQuestNodeID)))
				{
					SetTrue();
				}
				else
				{
					MessageSystem.AddListener(this, "Quest State Changed", questIDToCheck.value);
				}
			}
		}

		public override void StopChecking()
		{
			base.StopChecking();
			MessageSystem.RemoveListener(this);
		}

		void IMessageHandler.OnMessage(MessageArgs messageArgs)
		{
			if (!isChecking || messageArgs.values == null || messageArgs.values.Length < 2 || requiredQuestID == null)
			{
				return;
			}
			string parameter = messageArgs.parameter;
			if (object.Equals(questIDToCheck, parameter) && string.Equals(QuestMachineMessages.ArgToString(messageArgs.values[0]), requiredQuestNodeID.value))
			{
				object obj = messageArgs.values[1];
				QuestNodeState state = ((obj != null && obj.GetType() == typeof(QuestNodeState)) ? ((QuestNodeState)obj) : QuestNodeState.Inactive);
				if (IsConditionTrue(state))
				{
					SetTrue();
				}
			}
		}

		protected bool IsConditionTrue(QuestNodeState state)
		{
			if (!isNot)
			{
				return state == requiredState;
			}
			return state != requiredState;
		}

		public override bool Recheck()
		{
			alreadyTrue = IsConditionTrue(QuestMachine.GetQuestNodeState(questIDToCheck, requiredQuestNodeID));
			return alreadyTrue;
		}
	}
}
