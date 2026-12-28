using System.ComponentModel;
using LuXuan.DialogueSystem.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	[TrackClipType(typeof(StartDialogueTreePlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	[DisplayName("Start Dialogue Tree Track")]
	public class StartDialogueTreeTrack_SinglePortrait : StartDialogueTreeTrack<DialogueTimelineMediatorMono_SinglePortrait>
	{
		protected override Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, DialogueTimelineMediatorMono_SinglePortrait mediator, TimelineClip clip)
		{
			StartDialogueTreePlayableBehaviour playableBehaviorTemplateClone = (clip.asset as StartDialogueTreePlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(mediator);
			return ScriptPlayable<StartDialogueTreePlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
