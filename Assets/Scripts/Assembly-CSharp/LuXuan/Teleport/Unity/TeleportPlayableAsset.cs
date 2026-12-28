using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Teleport.Unity
{
	[Serializable]
	public class TeleportPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private TeleportPlayableBehaviour _template = new TeleportPlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public TeleportPlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (TeleportPlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<TeleportPlayableBehaviour>.Create(graph, _template);
		}
	}
}
