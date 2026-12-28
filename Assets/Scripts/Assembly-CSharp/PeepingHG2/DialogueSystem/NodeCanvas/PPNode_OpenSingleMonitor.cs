using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("開啟單一監控", 0)]
	[Category("監控")]
	[Description("開啟指定的監控畫面，並顯示一個簡單的關閉按鈕")]
	public class PPNode_OpenSingleMonitor : ActionBasedDTNode
	{
		[ParamLabel("監控ID")]
		public string MonitorId;

		public override string name => "開啟單一監控：" + MonitorId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.OpenSingleMonitor(MonitorId, HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
