using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("開始限時任務", 0)]
	[Category("劇情")]
	[Description("開始一個限時任務。任務啟動後會自動存檔並鎖定自動存檔功能，直到達成條件或時間結束。")]
	public class PPNode_StartMission : ActionBasedDTNode
	{
		[ParamLabel("任務描述")]
		public string MissionDesc;

		[ParamLabel("目標條件 ID")]
		public string TargetConditionId;

		[ParamLabel("限制時間 (秒)")]
		public float Duration = 30f;

		public override string name => $"開始任務：{MissionDesc} ({Duration}s)";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.StartMission(TargetConditionId, Duration, HandleStartComplete);
			return Status.Running;
		}

		private void HandleStartComplete()
		{
			NodeEnd();
		}
	}
}
