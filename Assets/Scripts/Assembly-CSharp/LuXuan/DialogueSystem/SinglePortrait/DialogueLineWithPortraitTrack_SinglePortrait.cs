using System.ComponentModel;
using LuXuan.DialogueSystem.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	[TrackClipType(typeof(DialogueLineWithPortraitPlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	[DisplayName("Dialogue Line with Portrait Track")]
	public class DialogueLineWithPortraitTrack_SinglePortrait : DialogueLineWithPortraitTrack<DialogueTimelineMediatorMono_SinglePortrait>
	{
		protected override Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, DialogueTimelineMediatorMono_SinglePortrait mediator, TimelineClip clip)
		{
			DialogueLineWithPortraitPlayableBehaviour playableBehaviorTemplateClone = (clip.asset as DialogueLineWithPortraitPlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(mediator);
			return ScriptPlayable<DialogueLineWithPortraitPlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
