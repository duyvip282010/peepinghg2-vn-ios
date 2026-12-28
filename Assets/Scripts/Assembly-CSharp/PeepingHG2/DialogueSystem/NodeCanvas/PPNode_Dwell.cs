using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("[舊版（棄用）]等待時間流逝", 0)]
	[Category("劇情")]
	[Description("已由「等待時間流逝」（PPNode_WaitDuration）取代")]
	[Color("d94a26")]
	public class PPNode_Dwell : ActionBasedDTNode
	{
		[ParamLabel("描述")]
		public string Desc;

		[ParamLabel("等待時間")]
		public float Duration;

		public override string name => $"等待時間流逝：{Duration} 秒";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.Dwell(Duration, HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
