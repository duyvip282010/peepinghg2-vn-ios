using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放場景物件動畫", 0)]
	[Category("劇情")]
	[Description("對場景上掛有 PPStoryAnimationTarget 的物件發 Animator trigger，例如傳送前的開門動畫。發完 trigger 立即推進下個節點，若要等動畫播完請在後面接「等待時間流逝」節點")]
	public class PPNode_PlayObjectAnimation : ActionBasedDTNode
	{
		[ParamLabel("動畫目標 Id")]
		public string TargetId;

		[ParamLabel("Animator Trigger 名稱")]
		public string TriggerName;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(TargetId) || string.IsNullOrEmpty(TriggerName))
				{
					return "⚠ 播放場景物件動畫：尚未設定目標或 trigger";
				}
				return "播放場景物件動畫：" + TargetId + "（trigger: " + TriggerName + "）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.PlayObjectAnimation(TargetId, TriggerName, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
