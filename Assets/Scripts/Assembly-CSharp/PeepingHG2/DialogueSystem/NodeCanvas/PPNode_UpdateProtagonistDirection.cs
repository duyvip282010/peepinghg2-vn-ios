using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Character;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("更新主角方向", 0)]
	[Category("角色控制")]
	[Description("更新主角方向")]
	public class PPNode_UpdateProtagonistDirection : ActionBasedDTNode
	{
		public CharacterView_Protagonist.ProtagonistFacingDirection Direction;

		public override string name => $"更新主角方向：{Direction}";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UpdateProtagonistDirection(Direction, HandleUpdateComplete);
			return Status.Running;
		}

		private void HandleUpdateComplete()
		{
			NodeEnd();
		}
	}
}
