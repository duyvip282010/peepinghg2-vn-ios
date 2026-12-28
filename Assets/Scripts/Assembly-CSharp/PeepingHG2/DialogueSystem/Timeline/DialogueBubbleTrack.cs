using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.DialogueSystem.Timeline
{
	[TrackColor(0.3f, 0.6f, 0.9f)]
	[TrackClipType(typeof(DialogueBubbleClip))]
	[TrackBindingType(typeof(Transform))]
	public class DialogueBubbleTrack : TrackAsset
	{
		public GameObject dialoguePrefab;

		private void Reset()
		{
		}

		protected override void OnCreateClip(TimelineClip clip)
		{
			base.OnCreateClip(clip);
			DialogueBubbleClip dialogueBubbleClip = clip.asset as DialogueBubbleClip;
			if (dialogueBubbleClip != null)
			{
				dialogueBubbleClip.dialoguePrefab = dialoguePrefab;
			}
		}

		public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
		{
			base.GatherProperties(director, driver);
			foreach (TimelineClip clip in GetClips())
			{
				DialogueBubbleClip dialogueBubbleClip = clip.asset as DialogueBubbleClip;
				if (dialogueBubbleClip != null)
				{
					dialogueBubbleClip.dialoguePrefab = dialoguePrefab;
				}
			}
		}
	}
}
