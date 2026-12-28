using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class SetTrackingQuestAction : QuestAction
	{
		[Tooltip("ID of quest for which this indicator state applies, or blank for this quest.")]
		[SerializeField]
		private StringField m_questID;

		[Tooltip("ID of entity whose indicator to set, or blank to set quest giver.")]
		[SerializeField]
		private StringField m_entityID;

		[Tooltip("Track quest in HUD.")]
		[SerializeField]
		private bool m_showInTrackHUD;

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

		public bool showInTrackHUD
		{
			get
			{
				return m_showInTrackHUD;
			}
			set
			{
				m_showInTrackHUD = value;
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
				return "Set Tracking";
			}
			return "Set Tracking: " + questID?.ToString() + " " + entityID?.ToString() + " " + showInTrackHUD;
		}

		public override void Execute()
		{
			Quest quest = (StringField.IsNullOrEmpty(questID) ? base.quest : QuestMachine.GetQuestInstance(questID, entityID));
			if (!(quest == null))
			{
				quest.showInTrackHUD = showInTrackHUD;
			}
		}
	}
}
