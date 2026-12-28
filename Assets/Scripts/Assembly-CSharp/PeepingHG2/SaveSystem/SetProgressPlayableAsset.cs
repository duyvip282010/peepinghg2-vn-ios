using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SetProgressPlayableAsset : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private SetProgressPlayableBehaviour _template = new SetProgressPlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public SetProgressPlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (SetProgressPlayableBehaviour)_template.Clone();
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SetProgressPlayableBehaviour>.Create(graph, _template);
		}
	}
}
