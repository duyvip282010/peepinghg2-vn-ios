using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("更新主角位置", 0)]
	[Category("角色控制")]
	[Description("更新主角位置")]
	public class PPNode_UpdateCharacterPos : ActionBasedDTNode
	{
		public PPLocationType LocationType;

		public Vector2 Position;

		public string State = "idle";

		public override string name => "更新角色位置";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UpdateProtagonistPosition(LocationType, Position, State);
			HandleMoveComplete();
			return Status.Running;
		}

		private void HandleMoveComplete()
		{
			NodeEnd();
		}
	}
}
