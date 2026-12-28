using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("初始化雙 CG 畫面", 0)]
	[Category("CG/Dual")]
	[Description("同時顯示兩個 CG，並設定初始左右版面比例（Slot A 占左側，Slot B 占右側）")]
	public class PPNode_InitDualCGView : ActionBasedDTNode
	{
		[ParamLabel("Slot A（左）")]
		public PPDualCGSlotSetting SlotA = new PPDualCGSlotSetting();

		[ParamLabel("Slot B（右）")]
		public PPDualCGSlotSetting SlotB = new PPDualCGSlotSetting();

		[ParamLabel("初始 Split Ratio（Slot A 占比，0~1）")]
		[Range(0f, 1f)]
		public float InitialSplitRatio = 0.5f;

		public override string name => $"初始化雙 CG：{SlotA.CGId} | {SlotB.CGId}  split={InitialSplitRatio:F2}";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowDualCGView(SlotA, SlotB, InitialSplitRatio, () =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
