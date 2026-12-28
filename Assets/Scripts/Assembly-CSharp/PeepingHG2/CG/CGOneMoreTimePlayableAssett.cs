using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGOneMoreTimePlayableAssett : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private CGOneMoreTimePlayableBehavior _template = new CGOneMoreTimePlayableBehavior();

		public ClipCaps clipCaps => ClipCaps.None;

		public CGOneMoreTimePlayableBehavior GetPlayableBehaviorTemplateClone()
		{
			return (CGOneMoreTimePlayableBehavior)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CGOneMoreTimePlayableBehavior>.Create(graph, _template);
		}
	}
}
