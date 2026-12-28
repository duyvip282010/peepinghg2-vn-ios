using System.Threading;
using Cysharp.Threading.Tasks;

namespace LuXuan.DialogueSystem
{
	public interface IStartDialogueUseCase
	{
		UniTask<bool> StartDialogueAsync(string dialogueId, CancellationToken cancellationToken);
	}
}
