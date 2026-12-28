namespace PixelCrushers.QuestMachine
{
	public interface IQuestHUD
	{
		bool isVisible { get; }

		void Show(QuestListContainer questListContainer);

		void Hide();

		void Toggle(QuestListContainer questListContainer);

		void Repaint(QuestListContainer questListContainer);

		bool IsGroupExpanded(string groupName);

		void ToggleGroup(string groupName);
	}
}
