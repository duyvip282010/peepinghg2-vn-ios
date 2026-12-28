using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline.InvestigationFusion
{
	[Serializable]
	public class InvestigationFusionClip : PlayableAsset, ITimelineClipAsset
	{
		public const float DefaultClipDuration = 0.5f;

		[Tooltip("合併後身分的角色 id（PPCharacterMergeRules 的 MergedCharacterId）")]
		public string MergedCharacterId;

		public ClipCaps clipCaps => ClipCaps.None;

		public override double duration => 0.5;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<InvestigationFusionBehaviour> scriptPlayable = ScriptPlayable<InvestigationFusionBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().MergedCharacterId = MergedCharacterId;
			return scriptPlayable;
		}

		public string GetLabel()
		{
			if (!string.IsNullOrEmpty(MergedCharacterId))
			{
				return "身分合併（" + MergedCharacterId + "）";
			}
			return "身分合併（未設定）";
		}
	}
}
