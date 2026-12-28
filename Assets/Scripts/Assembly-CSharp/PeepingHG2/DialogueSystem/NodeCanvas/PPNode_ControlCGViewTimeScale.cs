using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("控制 CG 時間速度", 0)]
	[Category("CG")]
	[Description("控制當前正在播放的 CG 時間速度")]
	public class PPNode_ControlCGViewTimeScale : ActionBasedDTNode
	{
		[ParamLabel("時間速度")]
		[Range(0f, 2f)]
		public float TimeScale = 0.5f;

		[ParamLabel("等待多久才進到下一個節點？")]
		public float WaitDuration = 3f;

		public override string name => $"控制 CG 時間速度，改為 {TimeScale} ，等待 {WaitDuration} 秒";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UpdateCGViewTimeScale(TimeScale, WaitDuration, HandleUpdateTimeScaleComplete);
			return Status.Running;
		}

		private void HandleUpdateTimeScaleComplete()
		{
			NodeEnd();
		}
	}
}
