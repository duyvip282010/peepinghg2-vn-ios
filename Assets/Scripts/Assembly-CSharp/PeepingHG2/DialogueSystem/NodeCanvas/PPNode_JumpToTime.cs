using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("更新時間", 0)]
	[Category("時間控制")]
	[Description("更新時間。\n・跳到指定時間：勾「是否相同」的維度不動、不發事件（兩個旗標各自獨立）\n・推進一個時段：早→午→晚→深夜→隔天早上（星期 +1），同 HUD 的推進時段\n・推進一天：星期 +1、時段不動，同 HUD 的推進日期\n三種都不看社畜大全的時間閘門；對話中推進，AdvancedTime／AdvancedDay 劇情會等這段對話結束後補查。")]
	public class PPNode_JumpToTime : ActionBasedDTNode
	{
		[ParamLabel("模式（跳到指定時間／推進一個時段／推進一天）")]
		public PPJumpTimeMode Mode;

		[ShowIf("Mode", 0)]
		[ParamLabel("是否相同時間")]
		public bool IsSameTimeOfDay;

		[ShowIf("Mode", 0)]
		[ParamLabel("時間")]
		public PPTimeOfDay TimeOfDay;

		[Space]
		[ShowIf("Mode", 0)]
		[ParamLabel("是否相同星期")]
		public bool IsSameWeekday;

		[ShowIf("Mode", 0)]
		[ParamLabel("星期")]
		public PPWeekday Weekday;

		public override string name
		{
			get
			{
				switch (Mode)
				{
				case PPJumpTimeMode.AdvanceTimeOfDay:
					return "推進一個時段";
				case PPJumpTimeMode.AdvanceWeekday:
					return "推進一天（時段不動）";
				default:
				{
					string text = "更新時間";
					if (!IsSameTimeOfDay)
					{
						text += $"，時間：{TimeOfDay}";
					}
					if (!IsSameWeekday)
					{
						text += $"，星期：{Weekday}";
					}
					if (IsSameTimeOfDay && IsSameWeekday)
					{
						text += "（時間與星期都不動）";
					}
					return text;
				}
				}
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			switch (Mode)
			{
			case PPJumpTimeMode.AdvanceTimeOfDay:
				Singleton<PPNodeAction>.Instance.AdvanceTime(HandleJumpComplete);
				break;
			case PPJumpTimeMode.AdvanceWeekday:
				Singleton<PPNodeAction>.Instance.AdvanceWeekday(HandleJumpComplete);
				break;
			default:
				Singleton<PPNodeAction>.Instance.JumpToTime(IsSameTimeOfDay, TimeOfDay, IsSameWeekday, Weekday, HandleJumpComplete);
				break;
			}
			return Status.Running;
		}

		private void HandleJumpComplete()
		{
			NodeEnd();
		}
	}
}
