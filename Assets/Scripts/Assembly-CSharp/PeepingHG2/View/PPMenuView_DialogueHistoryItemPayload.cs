namespace PeepingHG2.View
{
	public class PPMenuView_DialogueHistoryItemPayload
	{
		public readonly string SpeakerName;

		public readonly string DialogueText;

		public PPMenuView_DialogueHistoryItemPayload(string speakerName, string dialogueText)
		{
			SpeakerName = speakerName;
			DialogueText = dialogueText;
		}
	}
}
