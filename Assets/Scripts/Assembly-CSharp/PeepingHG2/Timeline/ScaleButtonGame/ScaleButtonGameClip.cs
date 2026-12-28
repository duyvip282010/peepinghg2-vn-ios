using System;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.ScaleButtonGame
{
	[Serializable]
	public class ScaleButtonGameClip : PlayableAsset
	{
		[Tooltip("此 Clip 在 Timeline 上的結束時間（絕對秒數），由 Editor 工具自動填入")]
		public double clipEnd;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<ScaleButtonGameBehaviour> scriptPlayable = ScriptPlayable<ScaleButtonGameBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().clipEnd = clipEnd;
			return scriptPlayable;
		}
	}
}
