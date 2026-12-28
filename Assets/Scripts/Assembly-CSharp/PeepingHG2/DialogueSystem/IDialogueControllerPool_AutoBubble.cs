using System;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueControllerPool_AutoBubble : IDisposable
	{
		IDialogueController_AutoBubble Get();

		void Return(IDialogueController_AutoBubble pooledObj);

		void Clear();
	}
}
