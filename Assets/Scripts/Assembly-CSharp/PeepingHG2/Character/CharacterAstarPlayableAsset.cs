using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Character
{
	[Serializable]
	public class CharacterAstarPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private CharacterAstarPlayableBehavior _template = new CharacterAstarPlayableBehavior();

		public override double duration => 0.20000000298023224;

		public ClipCaps clipCaps => ClipCaps.None;

		public CharacterAstarPlayableBehavior GetPlayableBehaviorTemplateClone()
		{
			return (CharacterAstarPlayableBehavior)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<CharacterAstarPlayableBehavior>.Create(graph, _template);
		}
	}
}
