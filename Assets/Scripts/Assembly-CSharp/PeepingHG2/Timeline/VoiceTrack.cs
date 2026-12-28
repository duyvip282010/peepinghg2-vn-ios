using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline
{
	[DisplayName("Voice Track")]
	[TrackClipType(typeof(VoiceClip))]
	[TrackColor(0.62f, 0.44f, 0.78f)]
	public sealed class VoiceTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return ScriptPlayable<VoiceTrackMixer>.Create(graph, inputCount);
		}
	}
}
