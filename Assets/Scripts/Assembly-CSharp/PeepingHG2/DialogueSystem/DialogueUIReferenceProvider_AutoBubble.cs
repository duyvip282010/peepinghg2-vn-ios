using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueUIReferenceProvider_AutoBubble : IDialogueUIReferenceProvider_AutoBubble
	{
		private readonly List<IDialogueUIReference_AutoBubble> _dialogueUIReferences = new List<IDialogueUIReference_AutoBubble>();

		public DialogueUIReferenceProvider_AutoBubble()
		{
			DialogueUIReference_AutoBubble[] collection = Object.FindObjectsByType<DialogueUIReference_AutoBubble>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			_dialogueUIReferences.AddRange(collection);
		}

		public IEnumerable<IDialogueUIReference_AutoBubble> GetAll()
		{
			return _dialogueUIReferences;
		}
	}
}
