using System;
using PeepingHG2.DialogueSystem.NodeCanvas;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.DialogueSystem.Timeline
{
	[Serializable]
	public class DialoguePlayableAsset : PlayableAsset
	{
		[ParamLabel("使用立繪")]
		public bool UpdatePortrait;

		public PPShowSpineSettingModel PortraitSettings = PPShowSpineSettingModel.Create("");

		public DialogueNodeLineParams DialogueLine = new DialogueNodeLineParams();

		[ParamLabel("強制完整播放")]
		[Tooltip("鎖住點擊/空白鍵推進，讓 clip 以正常速度播完整個長度（用於與演出同步）。尾端仍會照常暫停等待點擊。")]
		public bool ForceFullPlayback;

		public bool hasAdjacentClip;

		public bool isAtTimelineEnd;

		public bool isLastClipOfTrack;

		public double clipEnd;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<DialoguePlayableBehaviour> scriptPlayable = ScriptPlayable<DialoguePlayableBehaviour>.Create(graph);
			DialoguePlayableBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.UpdatePortrait = UpdatePortrait;
			behaviour.PortraitSettings = PortraitSettings;
			behaviour.DialogueLine = DialogueLine;
			behaviour.ForceFullPlayback = ForceFullPlayback;
			behaviour.hasAdjacentClip = hasAdjacentClip;
			behaviour.isAtTimelineEnd = isAtTimelineEnd;
			behaviour.isLastClipOfTrack = isLastClipOfTrack;
			behaviour.clipEnd = clipEnd;
			return scriptPlayable;
		}
	}
}
