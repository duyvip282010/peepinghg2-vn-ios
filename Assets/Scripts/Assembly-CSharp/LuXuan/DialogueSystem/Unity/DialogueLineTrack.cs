using System.Collections.Generic;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	public abstract class DialogueLineTrack<TMediator> : TrackAsset where TMediator : MonoBehaviour, IDialogueTimelineMediator
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			TMediator component = owener.GetComponent<TMediator>();
			return CreateDialoguePlayable(graph, owener, component, clip);
		}

		protected abstract Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, TMediator mediator, TimelineClip clip);

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			IEnumerable<TimelineClip> enumerable = GetClips();
			foreach (TimelineClip item in enumerable)
			{
				if (item.asset is DialogueLinePlayableAsset dialogueLinePlayableAsset)
				{
					dialogueLinePlayableAsset.GetPlayableBehavior().SetOverlappingClips(null, null);
				}
			}
			TimelineClipUtils.CheckOverlappingClips(enumerable, (TimelineClip clip, TimelineClip previousClip, TimelineClip nextClip) =>
			{
				if (clip.asset is DialogueLinePlayableAsset dialogueLinePlayableAsset2)
				{
					dialogueLinePlayableAsset2.GetPlayableBehavior().SetOverlappingClips(previousClip, nextClip);
				}
			});
			return ScriptPlayable<DialogueLineMixerPlayableBehaviour>.Create(graph, inputCount);
		}
	}
}
