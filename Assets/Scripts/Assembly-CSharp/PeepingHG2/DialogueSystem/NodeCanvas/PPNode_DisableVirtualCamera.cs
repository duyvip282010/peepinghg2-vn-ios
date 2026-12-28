using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("停用劇情虛擬鏡頭", 0)]
	[Category("鏡頭控制")]
	[Description("停用劇情專用的虛擬鏡頭")]
	public class PPNode_DisableVirtualCamera : ActionBasedDTNode
	{
		public override string name => "停用劇情虛擬鏡頭";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.DisableDialogueVirtualCamera();
			NodeEnd();
			return Status.Success;
		}
	}
}
