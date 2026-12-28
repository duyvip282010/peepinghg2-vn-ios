using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Playables;

namespace PeepingHG2.DialogueSystem.Timeline
{
	public class DialogueBehaviour : PlayableBehaviour
	{
		public LocalizedString localizedString;

		public bool isEmoji;

		public Sprite emojiSprite;

		public GameObject dialoguePrefab;

		public const float DefaultFadeDuration = 0.1667f;

		public float fadeDuration = 0.1667f;

		private const float MinVoiceHoldLeadSeconds = 0.1f;

		private GameObject dialogueInstance;

		private DialogueBubbleView dialogueBubble;

		private Transform parentTransform;

		private DialogueBubbleView lingeringBubble;

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (dialogueInstance != null)
			{
				if (dialogueBubble != null)
				{
					dialogueInstance.SetActive(value: true);
				}
				return;
			}
			parentTransform = info.output.GetUserData() as Transform;
			if (dialoguePrefab == null)
			{
				PPLog.Error("[Dialogue] Dialogue prefab is null! Make sure it's assigned in the Track.");
				return;
			}
			if (parentTransform == null)
			{
				PPLog.Error("[Dialogue] Parent transform is null! Make sure the track is bound to a Transform in the Timeline.");
				return;
			}
			foreach (Transform item in parentTransform)
			{
				DialogueBubbleView component = item.GetComponent<DialogueBubbleView>();
				if (component != null && component.IsLingering)
				{
					component.LingerThenDestroy(0f, fadeDuration);
				}
			}
			dialogueInstance = Object.Instantiate(dialoguePrefab, parentTransform);
			dialogueInstance.transform.localPosition = Vector3.zero;
			dialogueInstance.transform.localRotation = Quaternion.identity;
			dialogueInstance.transform.localScale = Vector3.one;
			dialogueBubble = dialogueInstance.GetComponent<DialogueBubbleView>();
			if (dialogueBubble == null)
			{
				PPLog.Error("[Dialogue] DialogueBubbleView component not found on prefab! Please add DialogueBubbleView component to your prefab.");
				DestroyBubble();
				return;
			}
			float availableSeconds = (float)(playable.GetDuration() - playable.GetTime()) - fadeDuration;
			dialogueBubble.Configure(isEmoji, emojiSprite, localizedString, availableSeconds);
			dialogueBubble.SetAlpha(0f);
			dialogueInstance.SetActive(value: true);
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (!(dialogueInstance == null) && !(dialogueBubble == null))
			{
				double duration = playable.GetDuration();
				double time = playable.GetTime();
				if (Application.isPlaying && !isEmoji && info.evaluationType == FrameData.EvaluationType.Playback && duration - time <= (double)Mathf.Max(fadeDuration, 0.1f))
				{
					dialogueBubble.TryHoldTimelineUntilVoiceEnds(playable.GetGraph().GetRootPlayable(0));
				}
				float alpha = 1f;
				if (fadeDuration > 0f)
				{
					float a = Mathf.Clamp01((float)time / fadeDuration);
					float b = ((Application.isPlaying && !isEmoji && (double)dialogueBubble.GetRemainingLingerSeconds() > duration - time) ? 1f : Mathf.Clamp01((float)(duration - time) / fadeDuration));
					alpha = Mathf.Min(a, b);
				}
				dialogueBubble.SetAlpha(alpha);
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			if (!(dialogueInstance == null) && !(info.effectiveWeight > 0f))
			{
				float lingerSeconds = GetLingerSeconds(info);
				if (lingerSeconds < 0f)
				{
					DestroyBubble();
					return;
				}
				lingeringBubble = dialogueBubble;
				dialogueInstance = null;
				dialogueBubble = null;
				lingeringBubble.LingerThenDestroy(lingerSeconds, fadeDuration);
			}
		}

		private float GetLingerSeconds(FrameData info)
		{
			if (!Application.isPlaying || dialogueBubble == null || isEmoji)
			{
				return -1f;
			}
			if (info.evaluationType != FrameData.EvaluationType.Playback)
			{
				return -1f;
			}
			float remainingLingerSeconds = dialogueBubble.GetRemainingLingerSeconds();
			if (remainingLingerSeconds <= 0f)
			{
				return -1f;
			}
			if (info.seekOccurred)
			{
				return 0f;
			}
			if (parentTransform != null)
			{
				foreach (Transform item in parentTransform)
				{
					DialogueBubbleView component = item.GetComponent<DialogueBubbleView>();
					if (component != null && component != dialogueBubble && !component.IsLingering && item.gameObject.activeSelf)
					{
						return 0f;
					}
				}
			}
			return remainingLingerSeconds;
		}

		public override void OnGraphStop(Playable playable)
		{
			DestroyBubble();
			if (lingeringBubble != null)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(lingeringBubble.gameObject);
				}
				else
				{
					Object.DestroyImmediate(lingeringBubble.gameObject);
				}
				lingeringBubble = null;
			}
		}

		private void DestroyBubble()
		{
			if (dialogueInstance != null)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(dialogueInstance);
				}
				else
				{
					Object.DestroyImmediate(dialogueInstance);
				}
				dialogueInstance = null;
				dialogueBubble = null;
			}
		}
	}
}
