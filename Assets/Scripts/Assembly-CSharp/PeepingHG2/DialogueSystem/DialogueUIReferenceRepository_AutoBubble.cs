using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueUIReferenceRepository_AutoBubble : IDialogueUIReferenceRepository_AutoBubble
	{
		private readonly Dictionary<DialogueActorId, IDialogueUIReference_AutoBubble> _uiRefs = new Dictionary<DialogueActorId, IDialogueUIReference_AutoBubble>();

		public IDialogueUIReference_AutoBubble this[DialogueActorId actorId]
		{
			get
			{
				return GetByActorId(actorId);
			}
			set
			{
				_uiRefs[actorId] = value;
			}
		}

		public void Add(IDialogueUIReference_AutoBubble refernce)
		{
			_uiRefs[refernce.Actor] = refernce;
		}

		public void AddRange(IEnumerable<IDialogueUIReference_AutoBubble> refernces)
		{
			foreach (IDialogueUIReference_AutoBubble refernce in refernces)
			{
				Add(refernce);
			}
		}

		public void Remove(IDialogueUIReference_AutoBubble refernce)
		{
			_uiRefs.Remove(refernce.Actor);
		}

		public void RemoveRange(IEnumerable<IDialogueUIReference_AutoBubble> refernces)
		{
			foreach (IDialogueUIReference_AutoBubble refernce in refernces)
			{
				Remove(refernce);
			}
		}

		public bool Contains(IDialogueUIReference_AutoBubble refernce)
		{
			return _uiRefs.ContainsKey(refernce.Actor);
		}

		public void Clear()
		{
			_uiRefs.Clear();
		}

		public IDialogueUIReference_AutoBubble GetByActorId(DialogueActorId actorId)
		{
			if (_uiRefs.TryGetValue(actorId, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
