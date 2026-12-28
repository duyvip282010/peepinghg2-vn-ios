namespace LuXuan.DialogueSystem
{
	public class StopDialogueUseCase : IStopDialogueUseCase
	{
		private readonly IDialogueNodeEditorMediator _nodeEditorMediator;

		public StopDialogueUseCase(IDialogueNodeEditorMediator nodeEditorMediator)
		{
			_nodeEditorMediator = nodeEditorMediator;
		}

		public void StopDialogue(string dialogueId)
		{
			_nodeEditorMediator.StopDialogue(dialogueId);
		}
	}
}
