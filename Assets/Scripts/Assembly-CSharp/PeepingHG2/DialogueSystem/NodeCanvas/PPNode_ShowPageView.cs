using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("打開介面", 0)]
	[Category("頁面控制")]
	[Description("打開指定的介面")]
	public class PPNode_ShowPageView : ActionBasedDTNode
	{
		public PPNodePageType PageType;

		public override string name
		{
			get
			{
				if (PageType == PPNodePageType.None)
				{
					return "沒有設定打開的介面";
				}
				string text = string.Empty;
				switch (PageType)
				{
				case PPNodePageType.Contract:
					text = "合約";
					break;
				case PPNodePageType.Elevator:
					text = "電梯";
					break;
				case PPNodePageType.ForceTo3FElevator:
					text = "強制只能到三樓電梯";
					break;
				case PPNodePageType.Transition:
					text = "黑幕轉場";
					break;
				case PPNodePageType.TutorialComputer:
					text = "業績教學電腦";
					break;
				case PPNodePageType.Shop:
					text = "商店";
					break;
				case PPNodePageType.SkillShop:
					text = "技能樹（性愛技能）";
					break;
				case PPNodePageType.ButtonShop:
					text = "按鈕商店";
					break;
				case PPNodePageType.Computer:
					text = "主角的電腦";
					break;
				case PPNodePageType.FridgeCalender:
					text = "冰箱週曆";
					break;
				case PPNodePageType.Plants:
					text = "植物";
					break;
				case PPNodePageType.DigitalLock:
					text = "經理辦公室電子門鎖";
					break;
				case PPNodePageType.Diagnosis:
					text = "伊織父親診斷書";
					break;
				case PPNodePageType.IoriComputer:
					text = "伊織的電腦";
					break;
				case PPNodePageType.AnnComputer:
					text = "杏的電腦";
					break;
				case PPNodePageType.RinComputer:
					text = "中野凜的電腦";
					break;
				case PPNodePageType.ManagerComputer:
					text = "經理的電腦";
					break;
				case PPNodePageType.TingComputer:
					text = "婷姊的電腦";
					break;
				case PPNodePageType.IchikaComputer:
					text = "一花的電腦";
					break;
				case PPNodePageType.RoomComputer:
					text = "主角房間的電腦";
					break;
				case PPNodePageType.AnnRoomComputer:
					text = "杏房間的電腦";
					break;
				case PPNodePageType.WaterPump:
					text = "水泵頁面";
					break;
				case PPNodePageType.LaserPointer:
					text = "雷射筆小遊戲";
					break;
				case PPNodePageType.PerpetualMotionMachine:
					text = "永動機";
					break;
				case PPNodePageType.BuildingSurveillance:
					text = "大樓監視器";
					break;
				case PPNodePageType.Block:
					text = "阻擋頁面";
					break;
				case PPNodePageType.HintBag:
					text = "聞內褲頁面";
					break;
				}
				return "打開 " + text;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.ShowPageView(PageType, HandleShowComplete);
			return Status.Running;
		}

		private void HandleShowComplete()
		{
			NodeEnd();
		}
	}
}
