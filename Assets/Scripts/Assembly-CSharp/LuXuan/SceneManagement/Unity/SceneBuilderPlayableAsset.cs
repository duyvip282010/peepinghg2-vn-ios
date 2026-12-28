using System;
using LuXuan.Unity.Attributes;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.SceneManagement.Unity
{
	[Serializable]
	public class SceneBuilderPlayableAsset : LPausablePlayableAsset, ITimelineClipAsset
	{
		[NoFoldOut]
		[SerializeField]
		private SceneBuilderPlayableBehaviour _template = new SceneBuilderPlayableBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public SceneBuilderPlayableBehaviour GetPlayableBehaviorTemplateClone()
		{
			return (SceneBuilderPlayableBehaviour)_template.Clone();
		}

		public override LPausablePlayableBehaviour GetPausablePlayableBehaviour()
		{
			return _template;
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SceneBuilderPlayableBehaviour>.Create(graph, _template);
		}
	}
}
