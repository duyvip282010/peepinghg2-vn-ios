using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[TrackClipType(typeof(CGFreeControlPlayableAsset))]
	[TrackColor(1f, 0.75f, 0f)]
	public class CGFreeControlTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ICGFreeControlTimelineMediator component = owener.GetComponent<ICGFreeControlTimelineMediator>();
			CGFreeControlPlayableBehavior playableBehaviorTemplateClone = (clip.asset as CGFreeControlPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<CGFreeControlPlayableBehavior>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
