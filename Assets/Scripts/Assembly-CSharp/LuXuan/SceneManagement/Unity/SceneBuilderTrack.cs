using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.SceneManagement.Unity
{
	[TrackClipType(typeof(SceneBuilderPlayableAsset))]
	[TrackColor(0.25f, 1f, 0.25f)]
	public class SceneBuilderTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			ISceneBuilderTimelineMediator component = owener.GetComponent<ISceneBuilderTimelineMediator>();
			SceneBuilderPlayableBehaviour playableBehaviorTemplateClone = (clip.asset as SceneBuilderPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(component);
			return ScriptPlayable<SceneBuilderPlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
