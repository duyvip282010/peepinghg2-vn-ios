using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public interface IDialogueUIReference_AutoBubble
	{
		DialogueActorId Actor { get; }

		Vector3 BubblePoint { get; }

		Vector3 ArrowTargetPoint { get; }
	}
}
