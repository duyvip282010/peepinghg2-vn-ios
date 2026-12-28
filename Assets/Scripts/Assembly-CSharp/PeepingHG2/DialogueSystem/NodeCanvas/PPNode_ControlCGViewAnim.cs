using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("改變 CG 畫面動畫", 0)]
	[Category("CG")]
	[Description("改變當前正在播放的 CG 畫面動畫")]
	[Color("d94a26")]
	public class PPNode_ControlCGViewAnim : ActionBasedDTNode
	{
		[ParamLabel("動畫名稱")]
		public string Anim = string.Empty;

		[ParamLabel("如果還沒有實裝 Spine ，暫時的圖片")]
		public Sprite TempChImg;

		public override string name => "這個節點棄用！改用「顯示 CG 畫面」";

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (string.IsNullOrEmpty(Anim))
			{
				if (TempChImg != null)
				{
					Singleton<PPNodeAction>.Instance.ShowFullImg(TempChImg, HandleUpdateAnimComplete);
				}
				else
				{
					NodeEnd();
				}
			}
			Singleton<PPNodeAction>.Instance.UpdateCGViewAnim(Anim, HandleUpdateAnimComplete);
			return Status.Running;
		}

		private void HandleUpdateAnimComplete()
		{
			NodeEnd();
		}
	}
}
