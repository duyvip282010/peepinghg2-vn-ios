using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("設定中野凜的羞恥心", 0)]
	[Category("劇情")]
	[Description("中野凜羞恥心")]
	public class PPNode_SetShameValue : ActionBasedDTNode
	{
		[ParamLabel("調整數值")]
		public int Value;

		public override string name => $"中野凜的羞恥心 {Value}%";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			int value = Mathf.Clamp(Singleton<PPMainApplication>.Instance.KeywordManager.ShameValue + Value, 0, 100);
			Singleton<PPNodeAction>.Instance.SetShameValue(value, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
