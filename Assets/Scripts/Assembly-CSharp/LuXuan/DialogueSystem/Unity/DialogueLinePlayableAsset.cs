using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	[Serializable]
	public class DialogueLinePlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private DialogueLinePlayableBehaviour _template = new DialogueLinePlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.Blending;

		public DialogueLinePlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (DialogueLinePlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public DialogueLinePlayableBehaviour GetPlayableBehavior()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<DialogueLinePlayableBehaviour>.Create(graph, _template);
		}
	}
}
