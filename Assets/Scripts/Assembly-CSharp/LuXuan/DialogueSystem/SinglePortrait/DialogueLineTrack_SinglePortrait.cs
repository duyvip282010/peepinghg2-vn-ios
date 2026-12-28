using System.ComponentModel;
using LuXuan.DialogueSystem.Unity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	[TrackClipType(typeof(DialogueLinePlayableAsset))]
	[TrackColor(0.008f, 0.698f, 0.655f)]
	[DisplayName("Dialogue Line Track")]
	public class DialogueLineTrack_SinglePortrait : DialogueLineTrack<DialogueTimelineMediatorMono_SinglePortrait>
	{
		protected override Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, DialogueTimelineMediatorMono_SinglePortrait mediator, TimelineClip clip)
		{
			DialogueLinePlayableBehaviour playableBehaviorTemplateClone = (clip.asset as DialogueLinePlayableAsset).GetPlayableBehaviorTemplateClone();
			playableBehaviorTemplateClone.SetMediator(mediator);
			return ScriptPlayable<DialogueLinePlayableBehaviour>.Create(graph, playableBehaviorTemplateClone);
		}
	}
}
