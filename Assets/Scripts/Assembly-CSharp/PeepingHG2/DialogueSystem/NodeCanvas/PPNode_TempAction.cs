using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("暫時功能", 0)]
	[Category("暫時")]
	[Description("企劃編輯時，如果程式還沒有對應的節點，可以先使用這個節點來顯示暫時功能")]
	public class PPNode_TempAction : ActionBasedDTNode
	{
		[ParamLabel("動作描述")]
		public string ActionDesc = string.Empty;

		public override string name => "[暫時功能] " + ActionDesc;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowTempAction(ActionDesc, HandleTempActionComplete);
			return Status.Running;
		}

		private void HandleTempActionComplete()
		{
			NodeEnd();
		}
	}
}
