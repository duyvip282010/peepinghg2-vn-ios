using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[Serializable]
	public class PlayCGPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private PlayCGPlayableBehavior _template = new PlayCGPlayableBehavior();

		public ClipCaps clipCaps => ClipCaps.None;

		public PlayCGPlayableBehavior GetPlayableBehaviorTemplateClone()
		{
			return (PlayCGPlayableBehavior)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<PlayCGPlayableBehavior>.Create(graph, _template);
		}
	}
}
