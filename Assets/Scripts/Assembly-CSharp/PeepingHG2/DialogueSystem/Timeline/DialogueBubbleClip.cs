using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Playables;

namespace PeepingHG2.DialogueSystem.Timeline
{
	[Serializable]
	public class DialogueBubbleClip : PlayableAsset
	{
		public LocalizedString localizedString;

		public bool isEmoji;

		public Sprite emojiSprite;

		[HideInInspector]
		public GameObject dialoguePrefab;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<DialogueBehaviour> scriptPlayable = ScriptPlayable<DialogueBehaviour>.Create(graph);
			DialogueBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.localizedString = localizedString;
			behaviour.isEmoji = isEmoji;
			behaviour.emojiSprite = emojiSprite;
			behaviour.dialoguePrefab = dialoguePrefab;
			return scriptPlayable;
		}
	}
}
