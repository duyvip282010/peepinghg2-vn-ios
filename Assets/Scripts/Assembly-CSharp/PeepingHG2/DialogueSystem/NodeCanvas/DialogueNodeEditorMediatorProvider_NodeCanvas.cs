using LuXuan.DialogueSystem;
using VContainer;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public class DialogueNodeEditorMediatorProvider_NodeCanvas : IDialogueNodeEditorMediatorProvider
	{
		private readonly DialogueNodeInjector _nodeInjector;

		private readonly DialogueTreeProvider_NodeCanvas _dialogueTreeProvider;

		private readonly DialogueTreeControllerPool _dialogueTreeControllerPool;

		public DialogueNodeEditorMediatorProvider_NodeCanvas(IObjectResolver objectResolver, DialogueTreeProvider_NodeCanvas dialogueTreeProvider, DialogueTreeControllerPool dialogueTreeControllerPool)
		{
			_nodeInjector = new DialogueNodeInjector(objectResolver);
			_dialogueTreeProvider = dialogueTreeProvider;
			_dialogueTreeControllerPool = dialogueTreeControllerPool;
		}

		public IDialogueNodeEditorMediator Create()
		{
			return new DialogueNodeEditorMediator_NodeCanvas(_nodeInjector, _dialogueTreeProvider, _dialogueTreeControllerPool);
		}
	}
}
