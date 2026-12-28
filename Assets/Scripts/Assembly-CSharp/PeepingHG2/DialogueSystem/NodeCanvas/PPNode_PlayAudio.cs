using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放音效", 0)]
	[Category("音效")]
	[Description("播放指定的音效")]
	public class PPNode_PlayAudio : ActionBasedDTNode
	{
		[ParamLabel("描述")]
		public string Desc;

		[ParamLabel("FMOD 音效路徑")]
		public string EventPath_FMOD;

		[ParamLabel("依音檔長度結束")]
		public bool EndWhenClipFinishes;

		[ParamLabel("自訂結束時間 (秒)")]
		public float CustomEndDuration;

		public override string name => "播放音效：" + Desc;

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			Singleton<PPNodeAction>.Instance.PlayAudio(EventPath_FMOD, EndWhenClipFinishes, CustomEndDuration, HandlePlayComplete);
			return Status.Running;
		}

		private void HandlePlayComplete()
		{
			NodeEnd();
		}
	}
}
