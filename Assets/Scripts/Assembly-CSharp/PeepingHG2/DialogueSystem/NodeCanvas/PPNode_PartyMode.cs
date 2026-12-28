using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("Party 環節", 0)]
	[Category("劇情")]
	[Description("啟動 Party Mode：鏡頭切到派對場地、參與角色搬到場地 prefab 的錨點並切成 party 狀態，玩家點擊 NPC 互動，按結束鈕後拉黑幕、自動歸位該場磁鐵、移除 condition、推進一格時段，才結束此節點。前面請接「黑幕轉場」讓切場發生在黑幕下；後面必須接「傳送到指定空間」把主角傳回日常版房間（傳送會把黑幕放下）。")]
	public class PPNode_PartyMode : ActionBasedDTNode
	{
		[ParamLabel("Party ID")]
		public string PartyId;

		public override string name => "Party 環節：" + PartyId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.StartPartyMode(PartyId, HandleFinish);
			return Status.Running;
		}

		private void HandleFinish()
		{
			NodeEnd();
		}
	}
}
