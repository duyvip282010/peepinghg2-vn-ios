namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public interface IDialogueNodeExecuteInterceptor
	{
		bool TryIntercept(ActionBasedDTNode node);
	}
}
