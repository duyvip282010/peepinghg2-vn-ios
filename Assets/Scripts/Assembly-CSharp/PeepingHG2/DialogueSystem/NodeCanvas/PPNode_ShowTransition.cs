using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("黑幕轉場", 0)]
	[Category("劇情")]
	[Description("黑幕轉場，0.5秒後會推下一個Node，客製化轉場時間只會影響黑幕持續時間，不會影響停留在此 Node 的時間")]
	[Color("000000")]
	public class PPNode_ShowTransition : ActionBasedDTNode
	{
		[ParamLabel("是否調整黑幕持續時間")]
		public bool haCustomDuration;

		[ParamLabel("客製化黑幕持續時間")]
		public float duration = 0.5f;

		public override string name => "黑幕轉場";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowTransition(haCustomDuration, duration, HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
