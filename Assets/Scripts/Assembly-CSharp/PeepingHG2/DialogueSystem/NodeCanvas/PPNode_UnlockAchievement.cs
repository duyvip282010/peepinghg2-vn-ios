using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("解鎖成就", 0)]
	[Category("劇情")]
	[Description("解鎖 Steam 成就，不擋劇情、立刻往下走。跳過劇情時照常解鎖，畫廊回放時不解鎖。Steam 沒開時會記在存檔，下次讀檔補發。")]
	public class PPNode_UnlockAchievement : ActionBasedDTNode
	{
		[ParamLabel("成就 API Name")]
		public string AchievementId;

		public override string name => "解鎖成就：" + AchievementId;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.UnlockAchievement(AchievementId);
			HandlePlayComplete();
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
