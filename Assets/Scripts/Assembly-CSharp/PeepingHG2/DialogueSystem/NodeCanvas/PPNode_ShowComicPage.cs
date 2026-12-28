using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("顯示漫畫頁", 0)]
	[Category("漫畫分鏡")]
	[Description("載入並淡入一頁漫畫（畫在對話框下層），一開始所有格子都不顯示，用「播放分鏡格」逐格打開。淡入一開始就推進下一個節點。已有漫畫頁時會換成這一頁。用「關閉漫畫頁」收掉；對話結束時還開著會自動關閉並印警告")]
	public class PPNode_ShowComicPage : ActionBasedDTNode
	{
		[PPComicId]
		[ParamLabel("漫畫 ID")]
		public string ComicId;

		[ParamLabel("淡入秒數")]
		public float FadeInDuration = 0.3f;

		public override string name
		{
			get
			{
				if (string.IsNullOrEmpty(ComicId))
				{
					return "沒有設定漫畫 ID";
				}
				return "顯示漫畫頁：" + ComicId;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			if (!string.IsNullOrEmpty(ComicId))
			{
				Singleton<PPNodeAction>.Instance.ShowComicPage(ComicId, FadeInDuration);
			}
			Singleton<PPNodeAction>.Instance.DelayAction(() =>
			{
				NodeEnd();
			});
			return Status.Running;
		}
	}
}
