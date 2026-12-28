using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("開啟玩家控制權", 0)]
	[Category("角色控制")]
	[Description("允許玩家控制角色移動與互動")]
	public class PPNode_EnablePlayerControl : ActionBasedDTNode
	{
		public override string name => "開啟玩家控制權";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.SetPlayerControllable(controllable: true, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
