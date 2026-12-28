using Common.Utilities;
using LuXuan.DialogueSystem;
using NodeCanvas.Framework;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	public abstract class PPNode_GetUnderwearBase : ActionBasedDTNode
	{
		protected abstract DialogueActorId TargetActorId { get; }

		protected abstract string DisplayName { get; }

		public override string name => "獲得內衣：" + DisplayName;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.GetUnderWear(TargetActorId, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
