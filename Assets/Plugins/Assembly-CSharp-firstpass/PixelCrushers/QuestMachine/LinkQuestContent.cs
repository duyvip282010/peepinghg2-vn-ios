using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class LinkQuestContent : QuestContent
	{
		[Tooltip("Linked content to show.")]
		[SerializeField]
		private int m_linkedContentID = -1;

		public int linkedContentID
		{
			get
			{
				return m_linkedContentID;
			}
			set
			{
				m_linkedContentID = value;
			}
		}

		public override string GetEditorName()
		{
			QuestContent questContent = ((quest != null) ? quest.GetContentByID(linkedContentID) : null);
			if (!(questContent == null))
			{
				return "Linked to: " + questContent.GetEditorName();
			}
			return "Link (unassigned)";
		}
	}
}
