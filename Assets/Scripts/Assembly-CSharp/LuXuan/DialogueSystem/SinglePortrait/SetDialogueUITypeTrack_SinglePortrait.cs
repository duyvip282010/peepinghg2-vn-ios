using System.ComponentModel;
using LuXuan.DialogueSystem.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	[TrackClipType(typeof(SetDialogueUITypePlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	[DisplayName("Set Dialogue UI Type Track")]
	public class SetDialogueUITypeTrack_SinglePortrait : SetDialogueUITypeTrack<DialogueTimelineMediatorMono_SinglePortrait>
	{
		protected override Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, DialogueTimelineMediatorMono_SinglePortrait mediator, TimelineClip clip)
		{
			SetDialogueUITypePlayableBehaviour playableBehaviorTemplateClone = (clip.asset as SetDialogueUITypePlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(mediator);
			return ScriptPlayable<SetDialogueUITypePlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
