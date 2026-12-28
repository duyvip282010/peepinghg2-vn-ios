using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Teleport.Unity
{
	[TrackClipType(typeof(TeleportPlayableAsset))]
	[TrackColor(0f, 1f, 0f)]
	public class TeleportTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ITeleportTimelineMediator component = owener.GetComponent<ITeleportTimelineMediator>();
			ITimelineManagerTrackMediator component2 = owener.GetComponent<ITimelineManagerTrackMediator>();
			TeleportPlayableBehaviour playableBehaviorTemplateClone = (clip.asset as TeleportPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component, component2);
			return ScriptPlayable<TeleportPlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
