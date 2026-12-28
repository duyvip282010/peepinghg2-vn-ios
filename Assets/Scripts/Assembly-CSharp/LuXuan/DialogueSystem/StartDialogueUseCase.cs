using System.Threading;
using Cysharp.Threading.Tasks;

namespace LuXuan.DialogueSystem
{
	public class StartDialogueUseCase : IStartDialogueUseCase
	{
		private readonly IDialogueNodeEditorMediator _nodeEditorMediator;

		public StartDialogueUseCase(IDialogueNodeEditorMediator nodeEditorMediator)
		{
			_nodeEditorMediator = nodeEditorMediator;
		}

		public async UniTask<bool> StartDialogueAsync(string dialogueId, CancellationToken cancellationToken)
		{
			return await _nodeEditorMediator.StartDialogueAsync(dialogueId, cancellationToken);
		}
	}
}
