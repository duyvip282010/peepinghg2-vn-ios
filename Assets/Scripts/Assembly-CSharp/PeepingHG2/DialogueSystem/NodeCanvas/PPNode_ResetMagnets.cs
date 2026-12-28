using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("磁鐵歸位", 0)]
	[Category("劇情")]
	[Description("將指定的冰箱磁鐵歸位到原始位置（脫離時間表格子）")]
	public class PPNode_ResetMagnets : ActionBasedDTNode
	{
		[ParamLabel("磁鐵ID列表")]
		public string[] MagnetIds = new string[0];

		public override string name => "磁鐵歸位：" + ((MagnetIds != null) ? string.Join(", ", MagnetIds) : string.Empty);

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ResetMagnets(MagnetIds, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
