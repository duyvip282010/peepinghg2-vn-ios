namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueUIPool_AutoBubble
	{
		IDialogueUI_AutoBubble Get();

		void Return(IDialogueUI_AutoBubble pooledObj);
	}
}
