using LuXuan.DialogueSystem;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueUIReference_AutoBubble : MonoBehaviour, IDialogueUIReference_AutoBubble
	{
		[SerializeField]
		private DialogueActorId _actor;

		[SerializeField]
		private Vector3 _localBubblePoint;

		[SerializeField]
		private Vector3 _localArrowTargetPoint;

		public DialogueActorId Actor => _actor;

		public Vector3 BubblePoint => transform.TransformPoint(_localBubblePoint);

		public Vector3 ArrowTargetPoint => transform.TransformPoint(_localArrowTargetPoint);

		public override string ToString()
		{
			return $"Actor: {_actor}, ReferencePoint: {BubblePoint}";
		}
	}
}
