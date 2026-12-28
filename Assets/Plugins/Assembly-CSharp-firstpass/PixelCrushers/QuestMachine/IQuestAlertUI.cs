using System.Collections.Generic;

namespace PixelCrushers.QuestMachine
{
	public interface IQuestAlertUI
	{
		void ShowAlert(string questID, List<QuestContent> contents);

		void ShowAlert(string message);

		void ShowAlert(StringField stringField);
	}
}
