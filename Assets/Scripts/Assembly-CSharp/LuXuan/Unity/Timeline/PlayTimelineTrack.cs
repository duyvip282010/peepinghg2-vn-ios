using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Unity.Timeline
{
	[TrackClipType(typeof(PlayTimelinePlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	public class PlayTimelineTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ITimelineManagerTrackMediator component = owener.GetComponent<ITimelineManagerTrackMediator>();
			PlayTimelinePlayableBehaviour playableBehaviorTemplateClone = (clip.asset as PlayTimelinePlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<PlayTimelinePlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
