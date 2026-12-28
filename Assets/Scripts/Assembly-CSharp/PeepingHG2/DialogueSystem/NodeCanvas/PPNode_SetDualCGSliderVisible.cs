using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("設定雙 CG Slider 顯示", 0)]
	[Category("CG/Dual")]
	[Description("顯示或隱藏雙 CG 畫面上的 Slider，立即推進至下一個節點")]
	public class PPNode_SetDualCGSliderVisible : ActionBasedDTNode
	{
		[ParamLabel("顯示 Slider")]
		public bool IsVisible = true;

		[ParamLabel("初始值（0~1）")]
		[Range(0f, 1f)]
		public float InitialValue;

		public override string name
		{
			get
			{
				if (!IsVisible)
				{
					return "雙CG Slider → 隱藏";
				}
				return $"雙CG Slider → 顯示  初始值={InitialValue:F2}";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.SetDualCGSliderVisible(IsVisible, InitialValue, () =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
