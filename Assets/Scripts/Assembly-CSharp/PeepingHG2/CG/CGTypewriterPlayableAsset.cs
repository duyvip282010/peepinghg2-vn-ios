using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.CG
{
	[Serializable]
	public class CGTypewriterPlayableAsset : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private CGTypewriterPlayableBehavior _template = new CGTypewriterPlayableBehavior();

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CGTypewriterPlayableBehavior>.Create(graph, _template);
		}
	}
}
