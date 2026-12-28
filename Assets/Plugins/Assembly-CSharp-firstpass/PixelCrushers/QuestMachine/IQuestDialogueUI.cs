using System.Collections.Generic;

namespace PixelCrushers.QuestMachine
{
	public interface IQuestDialogueUI
	{
		bool isVisible { get; }

		void ShowContents(QuestParticipantTextInfo speaker, List<QuestContent> contents);

		void ShowOfferConditionsUnmet(QuestParticipantTextInfo speaker, List<QuestContent> contents, List<Quest> quests);

		void ShowQuestList(QuestParticipantTextInfo speaker, List<QuestContent> activeQuestsContents, List<Quest> activeQuests, List<QuestContent> offerableQuestsContents, List<Quest> offerableQuests, QuestParameterDelegate selectHandler);

		void ShowOfferQuest(QuestParticipantTextInfo speaker, Quest quest, QuestParameterDelegate acceptHandler, QuestParameterDelegate declineHandler);

		void ShowActiveQuest(QuestParticipantTextInfo speaker, Quest quest, QuestParameterDelegate continueHandler, QuestParameterDelegate backHandler);

		void ShowCompletedQuest(QuestParticipantTextInfo speaker, List<Quest> quests);

		void Hide();
	}
}
