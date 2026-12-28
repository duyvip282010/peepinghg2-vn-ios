using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[TrackClipType(typeof(PlayCGPlayableAsset))]
	[TrackColor(1f, 0.4f, 0.4f)]
	public class PlayCGTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ICGTimelineMediator component = owener.GetComponent<ICGTimelineMediator>();
			PlayCGPlayableBehavior playableBehaviorTemplateClone = (clip.asset as PlayCGPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<PlayCGPlayableBehavior>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
