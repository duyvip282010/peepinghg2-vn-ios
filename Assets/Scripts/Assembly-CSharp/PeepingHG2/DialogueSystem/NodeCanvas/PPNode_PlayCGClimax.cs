using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("射精", 0)]
	[Category("CG")]
	[Color("2e86ff")]
	[Description("依目前 CG 每一軌在播的動畫，播放 CG 設定裡符合條件的射精（沒有符合就播預設），射精播完自動接餘韻")]
	public class PPNode_PlayCGClimax : ActionBasedDTNode
	{
		[ParamLabel("射精播完才推進")]
		public bool WaitForClimax = true;

		public override string name
		{
			get
			{
				if (!WaitForClimax)
				{
					return "射精（開始就推進）";
				}
				return "射精（播完才推進）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (WaitForClimax)
			{
				Singleton<PPNodeAction>.Instance.PlayCGClimax(() =>
				{
					NodeEnd();
				});
			}
			else
			{
				Singleton<PPNodeAction>.Instance.PlayCGClimax();
				Singleton<PPNodeAction>.Instance.DelayAction(() =>
				{
					NodeEnd();
				});
			}
			return Status.Running;
		}
	}
}
