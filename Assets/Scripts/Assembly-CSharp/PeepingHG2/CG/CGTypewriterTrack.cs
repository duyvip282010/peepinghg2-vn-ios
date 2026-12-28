using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[TrackClipType(typeof(CGTypewriterPlayableAsset))]
	[TrackBindingType(typeof(TMP_Text))]
	[TrackColor(0.259f, 0.686f, 0.541f)]
	[DisplayName("CG Typewriter Track")]
	public class CGTypewriterTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return ScriptPlayable<CGTypewriterMixerBehavior>.Create(graph, inputCount);
		}
	}
}
