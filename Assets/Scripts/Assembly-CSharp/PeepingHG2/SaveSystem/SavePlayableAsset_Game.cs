using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavePlayableAsset_Game : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private SavePlayableBehaviour_Game _template = new SavePlayableBehaviour_Game();

		public ClipCaps clipCaps => ClipCaps.None;

		public SavePlayableBehaviour_Game GetPlayableBehaviorTemplateClone()
		{
			return (SavePlayableBehaviour_Game)_template.Clone();
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SavePlayableBehaviour_Game>.Create(graph, _template);
		}
	}
}
