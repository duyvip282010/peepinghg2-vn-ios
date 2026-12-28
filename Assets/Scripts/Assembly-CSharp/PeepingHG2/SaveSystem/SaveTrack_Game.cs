using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.SaveSystem
{
	[TrackClipType(typeof(SavePlayableAsset_Game))]
	[TrackColor(1f, 0f, 1f)]
	public class SaveTrack_Game : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ISaveTimelineMediator_Game component = owener.GetComponent<ISaveTimelineMediator_Game>();
			SavePlayableBehaviour_Game playableBehaviorTemplateClone = (clip.asset as SavePlayableAsset_Game).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<SavePlayableBehaviour_Game>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
