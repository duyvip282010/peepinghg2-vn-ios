using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class SetQuestNodeStateQuestAction : QuestAction
	{
		[Tooltip("Quest to set. If assigned, this takes priority over Quest ID. If neither is set, uses this quest.")]
		[SerializeField]
		private Quest m_questToSet;

		[Tooltip("ID of quest. Used if Quest To Set is unassigned. Leave both blank to set this quest's state.")]
		[SerializeField]
		private StringField m_questID;

		[Tooltip("ID of quest node. Leave blank to set this quest node's state.")]
		[SerializeField]
		private StringField m_questNodeID;

		[Tooltip("New quest node state.")]
		[SerializeField]
		private QuestNodeState m_state;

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

		public StringField questNodeID
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_questNodeID) || questNode == null)
				{
					return m_questNodeID;
				}
				return questNode.id;
			}
			set
			{
				m_questNodeID = value;
			}
		}

		public QuestNodeState state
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
			if (questToSet != null)
			{
				if (!StringField.IsNullOrEmpty(questNodeID))
				{
					return "Set Quest Node State: Quest '" + quest.id?.ToString() + "' Node '" + questNodeID?.ToString() + "' to " + state;
				}
				return "Set Quest Node State: Quest '" + quest.id?.ToString() + "' Node (unspecified) to " + state;
			}
			if (!StringField.IsNullOrEmpty(m_questID))
			{
				if (!StringField.IsNullOrEmpty(questNodeID))
				{
					return "Set Quest Node State: Quest '" + m_questID?.ToString() + "' Node '" + questNodeID?.ToString() + "' to " + state;
				}
				return "Set Quest Node State: Quest '" + m_questID?.ToString() + "' Node (unspecified) to " + state;
			}
			if (!StringField.IsNullOrEmpty(questID))
			{
				return "Set Quest Node State: '" + questNodeID?.ToString() + "' to " + state;
			}
			return "Set Quest Node State: " + state;
		}

		public override void Execute()
		{
			if (QuestMachine.GetQuestNodeState(questIDToSet, questNodeID) != state)
			{
				QuestMachine.SetQuestNodeState(questIDToSet, questNodeID, state);
			}
		}
	}
}
