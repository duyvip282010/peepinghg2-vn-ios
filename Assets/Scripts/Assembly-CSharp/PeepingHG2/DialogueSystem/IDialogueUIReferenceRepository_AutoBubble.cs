using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueUIReferenceRepository_AutoBubble
	{
		IDialogueUIReference_AutoBubble this[DialogueActorId actorId] { get; set; }

		void Add(IDialogueUIReference_AutoBubble refernce);

		void AddRange(IEnumerable<IDialogueUIReference_AutoBubble> refernces);

		void Remove(IDialogueUIReference_AutoBubble refernce);

		void RemoveRange(IEnumerable<IDialogueUIReference_AutoBubble> refernces);

		bool Contains(IDialogueUIReference_AutoBubble refernce);

		void Clear();

		IDialogueUIReference_AutoBubble GetByActorId(DialogueActorId actorId);
	}
}
