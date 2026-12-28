using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("關閉玩家控制權", 0)]
	[Category("角色控制")]
	[Description("禁止玩家控制角色移動與互動")]
	public class PPNode_DisablePlayerControl : ActionBasedDTNode
	{
		public override string name => "關閉玩家控制權";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.SetPlayerControllable(controllable: false, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
