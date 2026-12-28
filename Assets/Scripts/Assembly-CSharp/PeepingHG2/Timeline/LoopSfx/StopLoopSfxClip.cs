using System;
using FMODUnity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline.LoopSfx
{
	[Serializable]
	public class StopLoopSfxClip : PlayableAsset, ITimelineClipAsset
	{
		public const float DefaultClipDuration = 0.5f;

		[Tooltip("要停掉的循環軌道 ID（程式呼叫 PPAudioManager.PlayLoop 時用的 trackId）。永動機是 perpetual_motion_machine")]
		public string LoopTrackId;

		[Tooltip("循環音效的淡出秒數，與收尾音同時開始。0 = 立刻切掉")]
		[Min(0f)]
		public float FadeOutDuration = 0.5f;

		[Tooltip("同時播放的收尾音（射後不理，不受 clip 長度影響）。留空 = 只停不播")]
		public EventReference TailSfx;

		public ClipCaps clipCaps => ClipCaps.None;

		public override double duration => 0.5;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<StopLoopSfxBehaviour> scriptPlayable = ScriptPlayable<StopLoopSfxBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}
	}
}
