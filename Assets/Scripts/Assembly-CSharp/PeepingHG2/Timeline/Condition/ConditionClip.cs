using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline.Condition
{
	[Serializable]
	public class ConditionClip : PlayableAsset, ITimelineClipAsset
	{
		[Tooltip("clip 開始時新增的條件 id（等同圖上的「新增條件」node）")]
		public List<string> AddConditionIds = new List<string>();

		[Tooltip("clip 開始時移除的條件 id（等同圖上的「移除條件」node）。\n同一個 clip 內先新增再移除，換曲時只會切一次歌")]
		public List<string> RemoveConditionIds = new List<string>();

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<ConditionBehaviour> scriptPlayable = ScriptPlayable<ConditionBehaviour>.Create(graph);
			ConditionBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.AddConditionIds = AddConditionIds;
			behaviour.RemoveConditionIds = RemoveConditionIds;
			return scriptPlayable;
		}
	}
}
