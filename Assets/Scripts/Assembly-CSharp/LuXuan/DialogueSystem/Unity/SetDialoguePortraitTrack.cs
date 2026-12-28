using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LuXuan.DialogueSystem.Unity
{
	public abstract class SetDialoguePortraitTrack<TMediator> : TrackAsset where TMediator : MonoBehaviour, IDialogueTimelineMediator
	{
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject owener, TimelineClip clip)
		{
			TMediator component = owener.GetComponent<TMediator>();
			return CreateDialoguePlayable(graph, owener, component, clip);
		}

		protected abstract Playable CreateDialoguePlayable(PlayableGraph graph, GameObject owener, TMediator mediator, TimelineClip clip);
	}
}
