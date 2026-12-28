using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.Video;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放影片", 0)]
	[Category("影片控制")]
	[Description("播放指定的影片並淡入")]
	public class PPNode_PlayVideo : ActionBasedDTNode
	{
		public VideoClip Clip;

		public float FadeDuration = 0.5f;

		public override string name
		{
			get
			{
				if (!(Clip != null))
				{
					return "播放影片 (未設定)";
				}
				return "播放影片 " + Clip.name;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.PlayVideo(Clip, FadeDuration, HandleComplete);
			return Status.Running;
		}

		private void HandleComplete()
		{
			NodeEnd();
		}
	}
}
