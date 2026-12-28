using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("自由互動環節", 0)]
	[Category("CG")]
	[Color("2e86ff")]
	[Description("進入自由互動環節，顯示調整速度、換裝、體位、配件等介面")]
	public class PPNode_FreeH : ActionBasedDTNode
	{
		[SerializeField]
		public bool isRepeatable;

		[HideInInspector]
		public string CGId;

		[HideInInspector]
		public int StartPosition;

		public override string name => "自由互動環節";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.StartFreeH(HandleFinish, isRepeatable, CGId, StartPosition);
			return Status.Running;
		}

		private void HandleFinish()
		{
			NodeEnd();
		}
	}
}
