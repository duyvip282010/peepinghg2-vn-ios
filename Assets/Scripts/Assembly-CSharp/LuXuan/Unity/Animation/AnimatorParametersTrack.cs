using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Unity.Animation
{
	[TrackClipType(typeof(AnimatorParametersPlayableAsset))]
	[TrackBindingType(typeof(Animator))]
	[TrackColor(0.106f, 0.134f, 0.544f)]
	public class AnimatorParametersTrack : TrackAsset
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			Animator trackBinding = owener.GetComponent<PlayableDirector>().GetGenericBinding(this) as Animator;
			AnimatorParametersPlayableBehavior playableBehaviorTemplateClone = (clip.asset as AnimatorParametersPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetTrackBinding(trackBinding);
			return ScriptPlayable<AnimatorParametersPlayableBehavior>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
