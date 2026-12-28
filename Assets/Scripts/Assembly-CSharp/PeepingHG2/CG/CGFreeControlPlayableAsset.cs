using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGFreeControlPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private CGFreeControlPlayableBehavior _template = new CGFreeControlPlayableBehavior();

		public ClipCaps clipCaps => ClipCaps.None;

		public CGFreeControlPlayableBehavior GetPlayableBehaviorTemplateClone()
		{
			return (CGFreeControlPlayableBehavior)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CGFreeControlPlayableBehavior>.Create(graph, _template);
		}
	}
}
