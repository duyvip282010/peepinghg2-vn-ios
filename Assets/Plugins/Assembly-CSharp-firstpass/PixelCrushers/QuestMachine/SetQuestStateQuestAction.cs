using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class SetQuestStateQuestAction : QuestAction
	{
		[Tooltip("Quest to set. If assigned, this takes priority over Quest ID. If neither is set, uses this quest.")]
		[SerializeField]
		private Quest m_questToSet;

		[Tooltip("ID of quest. Used if Quest To Set is unassigned. Leave both blank to set this quest's state.")]
		[SerializeField]
		private StringField m_questID;

		[Tooltip("New quest state.")]
		[SerializeField]
		private QuestState m_state;

		[Tooltip("Set all quest nodes to equivalent state.")]
		[SerializeField]
		private bool m_setQuestNodesToSame;

		public Quest questToSet
		{
			get
			{
				return m_questToSet;
			}
			set
			{
				m_questToSet = value;
			}
		}

		public StringField questID
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_questID) || !(quest != null))
				{
					return m_questID;
				}
				return quest.id;
			}
			set
			{
				m_questID = value;
			}
		}

		public QuestState state
		{
			get
			{
				return m_state;
			}
			set
			{
				m_state = value;
			}
		}

		public bool setQuestNodesToSame
		{
			get
			{
				return m_setQuestNodesToSame;
			}
			set
			{
				m_setQuestNodesToSame = value;
			}
		}

		public StringField questIDToSet
		{
			get
			{
				if (!(questToSet != null))
				{
					if (StringField.IsNullOrEmpty(questID))
					{
						return StringField.empty;
					}
					return questID;
				}
				return questToSet.id;
			}
		}

		public override string GetEditorName()
		{
			if (!(questToSet != null))
			{
				if (StringField.IsNullOrEmpty(m_questID))
				{
					return "Set Quest State: " + state;
				}
				return "Set Quest State: Quest '" + m_questID?.ToString() + "' to " + state;
			}
			return "Set Quest State: Quest '" + questToSet.id?.ToString() + "' to " + state;
		}

		public override void Execute()
		{
			bool flag = questToSet != null && StringField.IsNullOrEmpty(questID) && base.quest != null;
			if (flag)
			{
				base.quest.SetState(state);
			}
			else if (QuestMachine.GetQuestState(questIDToSet) != state)
			{
				QuestMachine.SetQuestState(questIDToSet, state);
			}
			if (!setQuestNodesToSame)
			{
				return;
			}
			Quest quest = (flag ? base.quest : QuestMachine.GetQuestInstance(questIDToSet));
			if (quest != null)
			{
				QuestNodeState equivalentQuestNodeState = GetEquivalentQuestNodeState(state);
				for (int i = 0; i < quest.nodeList.Count; i++)
				{
					quest.nodeList[i].SetStateRaw(equivalentQuestNodeState);
				}
			}
		}

		private QuestNodeState GetEquivalentQuestNodeState(QuestState state)
		{
			switch (state)
			{
			default:
				return QuestNodeState.Inactive;
			case QuestState.Active:
				return QuestNodeState.Active;
			case QuestState.Successful:
			case QuestState.Failed:
				return QuestNodeState.True;
			}
		}
	}
}
