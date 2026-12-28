using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[TrackClipType(typeof(CGOneMoreTimePlayableAssett))]
	[TrackColor(1f, 1f, 1f)]
	public class CGOneMoreTimeTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ICGOneMoreTimeTimelineMediator component = owener.GetComponent<ICGOneMoreTimeTimelineMediator>();
			CGOneMoreTimePlayableBehavior playableBehaviorTemplateClone = (clip.asset as CGOneMoreTimePlayableAssett).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<CGOneMoreTimePlayableBehavior>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
