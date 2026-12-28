namespace PixelCrushers.QuestMachine
{
	public interface IQuestJournalUI
	{
		bool isVisible { get; }

		void Show(QuestJournal questJournal);

		void Hide();

		void Toggle(QuestJournal questJournal);

		void Repaint(QuestJournal questJournal);

		bool IsGroupExpanded(string groupName);

		void ToggleGroup(string groupName);

		void SelectQuest(Quest quest);
	}
}
