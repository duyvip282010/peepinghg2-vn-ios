using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class SetDialoguePortraitPlayableAsset : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private SetDialoguePortraitPlayableBehaviour _template = new SetDialoguePortraitPlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public SetDialoguePortraitPlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (SetDialoguePortraitPlayableBehaviour)_template.Clone();
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SetDialoguePortraitPlayableBehaviour>.Create(graph, _template);
		}
	}
}
