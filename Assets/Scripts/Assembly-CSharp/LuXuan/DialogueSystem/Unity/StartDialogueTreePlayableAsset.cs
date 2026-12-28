using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class StartDialogueTreePlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private StartDialogueTreePlayableBehaviour _template = new StartDialogueTreePlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public StartDialogueTreePlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (StartDialogueTreePlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			StartDialogueTreePlayableBehaviour playableBehaviorTemplateClone = GetPlayableBehaviorTemplateClone();
			return ScriptPlayable<StartDialogueTreePlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
