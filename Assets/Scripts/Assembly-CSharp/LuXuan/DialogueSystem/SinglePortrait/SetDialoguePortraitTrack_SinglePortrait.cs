using System.ComponentModel;
using LuXuan.DialogueSystem.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	[TrackClipType(typeof(SetDialoguePortraitPlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	[DisplayName("Set Dialogue Portrait Track")]
	public class SetDialoguePortraitTrack_SinglePortrait : SetDialoguePortraitTrack<DialogueTimelineMediatorMono_SinglePortrait>
	{
		protected override Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, DialogueTimelineMediatorMono_SinglePortrait mediator, TimelineClip clip)
		{
			SetDialoguePortraitPlayableBehaviour playableBehaviorTemplateClone = (clip.asset as SetDialoguePortraitPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(mediator);
			return ScriptPlayable<SetDialoguePortraitPlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
