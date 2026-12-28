using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("調查紀錄身分合併演出", 0)]
	[Category("頁面控制")]
	[Description("打開調查紀錄的演出專用頁面，把兩個身分的卡片融合成一張新卡片。需要先在 PPCharacterMergeRules 設定合併規則，這裡填入合併後身分的角色 id。演出結束後才會繼續劇情。")]
	public class PPNode_PlayInvestigationFusion : ActionBasedDTNode
	{
		public string MergedCharacterId;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(MergedCharacterId))
				{
					return "沒有設定合併後身分的角色 id";
				}
				return "調查紀錄身分合併演出（" + MergedCharacterId + "）";
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.PlayInvestigationFusion(MergedCharacterId, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
