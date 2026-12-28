using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestJournalButton : MonoBehaviour
	{
		public void ToggleJournalUI()
		{
			QuestJournal questJournal = QuestMachine.GetQuestJournal();
			if (questJournal != null)
			{
				questJournal.ToggleJournalUI();
			}
			else if (Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: No Quest Journal found in scene. Cannot toggle journal UI.");
			}
		}

		public void ShowJournalUI()
		{
			QuestJournal questJournal = QuestMachine.GetQuestJournal();
			if (questJournal != null)
			{
				questJournal.ShowJournalUI();
			}
			else if (Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: No Quest Journal found in scene. Cannot show journal UI.");
			}
		}

		public void HideJournalUI()
		{
			QuestJournal questJournal = QuestMachine.GetQuestJournal();
			if (questJournal != null)
			{
				questJournal.HideJournalUI();
			}
			else if (Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: No Quest Journal found in scene. Cannot hide journal UI.");
			}
		}
	}
}
