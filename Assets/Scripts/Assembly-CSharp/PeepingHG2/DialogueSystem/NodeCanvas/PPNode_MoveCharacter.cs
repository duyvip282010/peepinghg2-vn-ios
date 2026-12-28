using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("(棄用)移動角色", 0)]
	[Category("角色控制")]
	[Description("移動角色到指定的位置")]
	public class PPNode_MoveCharacter : ActionBasedDTNode
	{
		public PPNodeMoveData[] MoveDataList;

		public override string name
		{
			get
			{
				if (MoveDataList == null || MoveDataList.Length == 0)
				{
					return "沒有設定移動角色";
				}
				IEnumerable<string> enumerable = from data in MoveDataList
					where data != null && !string.IsNullOrEmpty(data.MoveId)
					select data.MoveId;
				if (!enumerable.Any())
				{
					return "沒有設定移動角色";
				}
				return "移動角色：" + string.Join(", ", enumerable);
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.MoveCharacter(MoveDataList, HandleMoveComplete);
			return Status.Running;
		}

		private void HandleMoveComplete()
		{
			NodeEnd();
		}
	}
}
