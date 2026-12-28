using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueLineWithPortraitPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private DialogueLineWithPortraitPlayableBehaviour _template = new DialogueLineWithPortraitPlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.Blending;

		public DialogueLineWithPortraitPlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (DialogueLineWithPortraitPlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public DialogueLineWithPortraitPlayableBehaviour GetPlayableBehavior()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<DialogueLineWithPortraitPlayableBehaviour>.Create(graph, _template);
		}
	}
}
