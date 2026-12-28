using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("啟用劇情虛擬鏡頭", 0)]
	[Category("鏡頭控制")]
	[Description("啟用並設置劇情專用的虛擬鏡頭位置")]
	public class PPNode_EnableVirtualCamera : ActionBasedDTNode
	{
		[ParamLabel("鏡頭目標位置")]
		public Vector2 TargetPosition;

		public override string name => $"啟用劇情虛擬鏡頭 (位置: {TargetPosition})";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.EnableDialogueVirtualCamera(TargetPosition);
			NodeEnd();
			return Status.Success;
		}
	}
}
