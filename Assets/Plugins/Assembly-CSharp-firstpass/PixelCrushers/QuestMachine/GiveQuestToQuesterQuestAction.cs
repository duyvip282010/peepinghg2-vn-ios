using UnityEngine;
using UnityEngine.Serialization;

namespace PixelCrushers.QuestMachine
{
	public class GiveQuestToQuesterQuestAction : QuestAction
	{
		[HelpBox("Gives a quest to a quester and activates it. Leave Quester ID blank to give to the default player quest journal. Assigns this quest's quest giver as the quest giver.", HelpBoxMessageType.None)]
		[Tooltip("Quest to give to quester. If assigned, you can leave Quest ID To Give unassigned. Quest To Give takes precedence over Quest ID To Give.")]
		[SerializeField]
		private Quest m_questToGive;

		[Tooltip("ID of quest to give to quester. If assigned, you can leave Quest To Give unassigned. Quest To Give takes precedence over Quest ID To Give.")]
		[SerializeField]
		private StringField m_questIDToGive;

		[Tooltip("Leave blank to give to default player quest journal.")]
		[SerializeField]
		[FormerlySerializedAs("questerID")]
		private StringField m_questerID = new StringField();

		public Quest questToGive
		{
			get
			{
				return m_questToGive;
			}
			set
			{
				m_questToGive = value;
			}
		}

		public StringField questIDToGive
		{
			get
			{
				return m_questIDToGive;
			}
			set
			{
				m_questIDToGive = value;
			}
		}

		public StringField questerID
		{
			get
			{
				return m_questerID;
			}
			set
			{
				m_questerID = value;
			}
		}

		public override string GetEditorName()
		{
			string text;
			if (questToGive != null)
			{
				text = "'" + questToGive.id?.ToString() + "'";
			}
			else
			{
				text = ((!StringField.IsNullOrEmpty(questIDToGive)) ? ("'" + questIDToGive?.ToString() + "'") : "<none>");
			}
			string text2 = (StringField.IsNullOrEmpty(questerID) ? "Player" : questerID.value);
			return "Give Quest " + text + " to " + text2;
		}

		public override void Execute()
		{
			base.Execute();
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: " + GetEditorName());
			}
			Quest quest;
			if (questToGive != null)
			{
				quest = QuestMachine.GiveQuestToQuester(questToGive, questerID);
			}
			else
			{
				quest = ((!StringField.IsNullOrEmpty(questIDToGive)) ? QuestMachine.GiveQuestToQuester(questIDToGive, questerID) : null);
			}
			if (quest != null)
			{
				quest.questGiverID = base.quest.questGiverID;
				if (!StringField.IsNullOrEmpty(base.quest.questGiverID))
				{
					quest.tagDictionary.SetTag("{QUESTGIVERID}", base.quest.questGiverID);
					quest.tagDictionary.SetTag("{QUESTGIVER}", base.quest.tagDictionary.GetTagValue("{QUESTGIVER}", string.Empty));
				}
			}
		}
	}
}
