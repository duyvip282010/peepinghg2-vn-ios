using System.Collections.Generic;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueUIReferenceProvider_AutoBubble
	{
		IEnumerable<IDialogueUIReference_AutoBubble> GetAll();
	}
}
