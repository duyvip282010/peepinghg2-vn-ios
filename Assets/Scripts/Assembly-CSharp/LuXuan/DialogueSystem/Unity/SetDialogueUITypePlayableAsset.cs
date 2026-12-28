using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class SetDialogueUITypePlayableAsset : PlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private SetDialogueUITypePlayableBehaviour _template = new SetDialogueUITypePlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public SetDialogueUITypePlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (SetDialogueUITypePlayableBehaviour)_template.Clone();
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SetDialogueUITypePlayableBehaviour>.Create(graph, _template);
		}
	}
}
