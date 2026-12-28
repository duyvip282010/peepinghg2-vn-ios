using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("重置鏡頭追蹤回主角", 0)]
	[Category("鏡頭控制")]
	[Description("重置鏡頭追蹤回主角位置")]
	public class PPNode_ResetFollowCamera : ActionBasedDTNode
	{
		[ParamLabel("移動哪個地方的鏡頭")]
		public PPLocationType LocationType;

		public override string name => $"重置 {LocationType} 鏡頭追蹤回主角位置";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ResetFollowCamera(LocationType, HandleResetComplete);
			return Status.Running;
		}

		private void HandleResetComplete()
		{
			NodeEnd();
		}
	}
}
