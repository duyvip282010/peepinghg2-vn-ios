using System.Collections.Generic;
using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("依 CG 動畫分支", 0)]
	[Category("CG")]
	[Color("2e86ff")]
	[Description("看目前 CG 每一軌正在播的動畫（可再限定服裝／變化）決定走哪條線（條件寫法同射精規則），常接在射精節點後面依體位接不同劇情。\n第 1 條線＝都不符合；第 2 條線起＝分支 1、2…，由上往下第一條符合的就走。\n要放在關閉 CG 之前。")]
	public class PPNode_CGAnimationBranch : ActionBasedDTNode
	{
		private const int k_FallbackOutput = 0;

		[HideInInspector]
		public string CGId = string.Empty;

		[HideInInspector]
		public List<PPCGAnimationBranch> Branches = new List<PPCGAnimationBranch>();

		public override string name
		{
			get
			{
				if (!string.IsNullOrEmpty(CGId))
				{
					return "依 CG 動畫分支：" + CGId;
				}
				return "依 CG 動畫分支";
			}
		}

		public override int maxOutConnections => (Branches?.Count ?? 0) + 1;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			int num = Singleton<PPNodeAction>.Instance.ResolveCGAnimationBranch(CGId, Branches);
			int num2 = ((num >= 0) ? (num + 1) : 0);
			if (num2 >= outConnections.Count)
			{
				PPLog.Warning($"[CGAnimationBranch] {name}：分支 {num + 1} 沒有接線，改走「都不符合」");
				num2 = 0;
			}
			if (outConnections.Count == 0)
			{
				PPLog.Error("[CGAnimationBranch] " + name + "：一條線都沒接，對話樹會在這裡結束");
			}
			NodeEnd(num2);
			return Status.Running;
		}
	}
}
