using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.SaveSystem
{
	[TrackClipType(typeof(SetProgressPlayableAsset))]
	[TrackColor(1f, 0f, 0.5f)]
	public class SetProgressTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			IProgressSaveTimelineMediator component = owener.GetComponent<IProgressSaveTimelineMediator>();
			ISaveTimelineMediator_Game component2 = owener.GetComponent<ISaveTimelineMediator_Game>();
			SetProgressPlayableBehaviour playableBehaviorTemplateClone = (clip.asset as SetProgressPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component, component2);
			return ScriptPlayable<SetProgressPlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
