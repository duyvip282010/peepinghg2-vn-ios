using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	public class AnimatorParametersPlayableAsset : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private AnimatorParametersPlayableBehavior _template = new AnimatorParametersPlayableBehavior();

		public ClipCaps clipCaps => ClipCaps.None;

		public AnimatorParametersPlayableBehavior GetPlayableBehaviorTemplateClone()
		{
			return (AnimatorParametersPlayableBehavior)_template.Clone();
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<AnimatorParametersPlayableBehavior>.Create(graph, _template);
		}
	}
}
