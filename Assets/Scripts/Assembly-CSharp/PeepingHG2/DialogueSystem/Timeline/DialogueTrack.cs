using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.DialogueSystem.Timeline
{
	[TrackColor(0.855f, 0.8623f, 0.87f)]
	[TrackClipType(typeof(DialoguePlayableAsset))]
	[TrackBindingType(typeof(PlayableDirector))]
	public class DialogueTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return ScriptPlayable<DialoguePlayableMixer>.Create(graph, inputCount);
		}
	}
}
