using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.Unity.Timeline
{
	[Serializable]
	public class PlayTimelinePlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private PlayTimelinePlayableBehaviour _template = new PlayTimelinePlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public PlayTimelinePlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (PlayTimelinePlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<PlayTimelinePlayableBehaviour>.Create(graph, _template);
		}
	}
}
