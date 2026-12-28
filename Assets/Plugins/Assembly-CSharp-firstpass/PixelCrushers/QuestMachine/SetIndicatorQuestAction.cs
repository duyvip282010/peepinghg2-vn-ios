using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class SetIndicatorQuestAction : QuestAction
	{
		[Tooltip("ID of quest for which this indicator state applies, or blank for this quest.")]
		[SerializeField]
		private StringField m_questID;

		[Tooltip("ID of entity whose indicator to set, or blank to set quest giver.")]
		[SerializeField]
		private StringField m_entityID;

		[Tooltip("Quest indicator state to set on the entity.")]
		[SerializeField]
		private QuestIndicatorState m_questIndicatorState;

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

		public StringField entityID
		{
			get
			{
				return m_entityID;
			}
			set
			{
				m_entityID = value;
			}
		}

		public QuestIndicatorState questIndicatorState
		{
			get
			{
				return m_questIndicatorState;
			}
			set
			{
				m_questIndicatorState = value;
			}
		}

		public string runtimeEntityID
		{
			get
			{
				string stringValue = StringField.GetStringValue(entityID);
				if (!string.IsNullOrEmpty(stringValue) || !(quest != null))
				{
					return QuestMachineTags.ReplaceTags(stringValue, quest);
				}
				return StringField.GetStringValue(quest.questGiverID);
			}
		}

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(entityID))
			{
				return "Set Indicator";
			}
			return "Set Indicator: " + questID?.ToString() + " " + entityID?.ToString() + " " + questIndicatorState;
		}

		public override void Execute()
		{
			Quest quest = (StringField.IsNullOrEmpty(questID) ? base.quest : QuestMachine.GetQuestInstance(questID, entityID));
			if (!(quest == null))
			{
				quest.SetQuestIndicatorState(runtimeEntityID, questIndicatorState);
			}
		}
	}
}
