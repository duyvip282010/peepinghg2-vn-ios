using System.Collections;
using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.ScriptableObjects;
using UnityEngine;

namespace PeepingHG2.View
{
	public class DialogueBubbleController : MonoBehaviour
	{
		[SerializeField]
		private DialogueBubbleView m_View;

		private string m_ActorId;

		private string m_EndDialogueId;

		private float m_LifeTime;

		private Coroutine m_LifeTimeCoroutine;

		private Coroutine m_BehaviorCoroutine;

		private PPInteractableObjModel m_Model;

		private bool m_IsProtagonist;

		private bool m_IsStopping;

		private float m_LifeTimeEndTime;

		private const float FADE_DURATION = 0.34f;

		public string ActorId => m_ActorId;

		public static Transform ResolveAnchor(string actorId)
		{
			if (actorId == "Protagonist")
			{
				PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
				if (instance == null)
				{
					PPLog.Warning("[DialogueBubbleController] ResolveAnchor(" + actorId + "): PPSceneFinder is not ready yet, cannot resolve protagonist anchor.");
					return null;
				}
				CharacterView_Protagonist playerView = instance.PlayerView;
				Transform transform = ((playerView != null) ? playerView.BubbleAnchor : null);
				if (!(transform != null) || !transform.gameObject.activeInHierarchy)
				{
					return null;
				}
				return transform;
			}
			PPMainApplication instance2 = Singleton<PPMainApplication>.Instance;
			if (instance2 == null || instance2.InteractableManager == null)
			{
				PPLog.Warning("[DialogueBubbleController] ResolveAnchor(" + actorId + "): PPMainApplication is not initialized yet (InteractableManager is null). Bubble request happened before game initialization finished.");
				return null;
			}
			PPInteractableObjModel interactableObjModel = instance2.InteractableManager.GetInteractableObjModel(actorId);
			if (interactableObjModel == null)
			{
				PPLog.Warning("[DialogueBubbleController] ResolveAnchor(" + actorId + "): no InteractableObjModel found for this actor id, check the actor id setting.");
				return null;
			}
			if (interactableObjModel.View == null)
			{
				return null;
			}
			return interactableObjModel.View.GetBubbleAnchor();
		}

		public void Init(string actorId, DialogueBubbleConfig config)
		{
			m_ActorId = actorId;
			m_EndDialogueId = config.EndDialogueId;
			m_LifeTime = config.LifeTime;
			m_IsStopping = false;
			m_LifeTimeEndTime = ((string.IsNullOrEmpty(m_EndDialogueId) && m_LifeTime > 0f) ? (Time.time + m_LifeTime) : float.PositiveInfinity);
			if (m_View == null)
			{
				PPLog.Error("[TextBubblePrefab] View is null!");
				return;
			}
			m_View.CanvasGroup.DOKill();
			m_View.EmojiRenderer.DOKill();
			m_IsProtagonist = actorId == "Protagonist";
			m_Model = (m_IsProtagonist ? null : Singleton<PPMainApplication>.Instance.InteractableManager.GetInteractableObjModel(actorId));
			Transform currentAnchor = GetCurrentAnchor();
			if (currentAnchor != null)
			{
				transform.position = currentAnchor.position;
			}
			if (config.Behaviors == null || config.Behaviors.Count == 0)
			{
				PPLog.Warning("[DialogueBubbleController] Config for " + actorId + " has no behaviors.");
				m_View.SetAlpha(0f);
			}
			else if (config.Behaviors.Count == 1)
			{
				m_View.SetAlpha(0f);
				ApplyStep(config.Behaviors[0], float.PositiveInfinity, forceFadeIn: true);
			}
			else
			{
				m_View.SetAlpha(0f);
				m_BehaviorCoroutine = StartCoroutine(RunBehaviorSequence(config));
			}
			if (!string.IsNullOrEmpty(m_EndDialogueId))
			{
				Singleton<PPMainApplication>.Instance.OnDialogueStarted += HandleDialogueStarted;
			}
			else if (m_LifeTime > 0f)
			{
				m_LifeTimeCoroutine = StartCoroutine(LifeTimeRoutine());
			}
		}

		private Transform GetCurrentAnchor()
		{
			if (m_IsProtagonist)
			{
				CharacterView_Protagonist playerView = Singleton<PPSceneFinder>.Instance.PlayerView;
				Transform transform = ((playerView != null) ? playerView.BubbleAnchor : null);
				if (!(transform != null) || !transform.gameObject.activeInHierarchy)
				{
					return null;
				}
				return transform;
			}
			if (m_Model == null || m_Model.View == null)
			{
				return null;
			}
			return m_Model.View.GetBubbleAnchor();
		}

		private void LateUpdate()
		{
			if (!m_IsStopping)
			{
				Transform currentAnchor = GetCurrentAnchor();
				if (currentAnchor == null)
				{
					Stop();
				}
				else
				{
					transform.position = currentAnchor.position;
				}
			}
		}

		private IEnumerator RunBehaviorSequence(DialogueBubbleConfig config)
		{
			List<BubbleBehaviorStep> behaviors = config.Behaviors;
			int index = 0;
			while (true)
			{
				if (index >= behaviors.Count)
				{
					if (!config.IsRepeating)
					{
						break;
					}
					index = 0;
				}
				BubbleBehaviorStep bubbleBehaviorStep = behaviors[index];
				bool flag = !config.IsRepeating && index == behaviors.Count - 1;
				ApplyStep(bubbleBehaviorStep, flag ? float.PositiveInfinity : bubbleBehaviorStep.Duration);
				yield return new WaitForSeconds(bubbleBehaviorStep.Duration);
				while (m_View.GetRemainingVoiceSeconds() > 0f)
				{
					yield return null;
				}
				index++;
			}
		}

		private void ApplyStep(BubbleBehaviorStep step, float stepSeconds, bool forceFadeIn = false)
		{
			float endValue = 1f;
			switch (step.Type)
			{
			case BubbleBehaviorType.Text:
			{
				float availableSeconds = Mathf.Min(stepSeconds, m_LifeTimeEndTime - Time.time);
				m_View.Configure(isEmoji: false, null, step.TextContent, availableSeconds);
				break;
			}
			case BubbleBehaviorType.Emoji:
				m_View.Configure(isEmoji: true, step.EmojiSprite, null);
				break;
			case BubbleBehaviorType.Hide:
				endValue = 0f;
				m_View.StopVoice();
				break;
			}
			if (step.Type == BubbleBehaviorType.Hide)
			{
				if (m_View.EmojiRenderer.gameObject.activeSelf)
				{
					m_View.EmojiRenderer.DOFade(endValue, 0.34f);
				}
				else
				{
					m_View.CanvasGroup.DOFade(endValue, 0.34f);
				}
			}
			else if (m_View.EmojiRenderer.gameObject.activeSelf)
			{
				m_View.EmojiRenderer.DOFade(endValue, 0.34f);
			}
			else
			{
				m_View.CanvasGroup.DOFade(endValue, 0.34f);
			}
		}

		private void HandleDialogueStarted(string dialogueId)
		{
			if (dialogueId == m_EndDialogueId)
			{
				Stop();
			}
		}

		private IEnumerator LifeTimeRoutine()
		{
			yield return new WaitForSeconds(m_LifeTime);
			if (m_View.GetRemainingVoiceSeconds() > 0f)
			{
				if (m_BehaviorCoroutine != null)
				{
					StopCoroutine(m_BehaviorCoroutine);
					m_BehaviorCoroutine = null;
				}
				while (m_View.GetRemainingVoiceSeconds() > 0f)
				{
					yield return null;
				}
			}
			Stop();
		}

		public void Stop()
		{
			if (!m_IsStopping)
			{
				m_IsStopping = true;
				if (!string.IsNullOrEmpty(m_EndDialogueId) && Singleton<PPMainApplication>.Instance != null)
				{
					Singleton<PPMainApplication>.Instance.OnDialogueStarted -= HandleDialogueStarted;
				}
				if (m_LifeTimeCoroutine != null)
				{
					StopCoroutine(m_LifeTimeCoroutine);
					m_LifeTimeCoroutine = null;
				}
				if (m_BehaviorCoroutine != null)
				{
					StopCoroutine(m_BehaviorCoroutine);
					m_BehaviorCoroutine = null;
				}
				m_View.StopVoice();
				Tweener tweener = null;
				tweener = ((!m_View.EmojiRenderer.gameObject.activeSelf) ? ((Tweener)m_View.CanvasGroup.DOFade(0f, 0.34f)) : ((Tweener)m_View.EmojiRenderer.DOFade(0f, 0.34f)));
				if (tweener != null)
				{
					tweener.OnComplete(FinalizeReturnToPool);
				}
				else
				{
					FinalizeReturnToPool();
				}
			}
		}

		private void FinalizeReturnToPool()
		{
			Singleton<DialogueBubbleManager>.Instance.ReturnToPool(this);
		}

		private void OnDisable()
		{
			if (!string.IsNullOrEmpty(m_EndDialogueId) && Singleton<PPMainApplication>.Instance != null)
			{
				Singleton<PPMainApplication>.Instance.OnDialogueStarted -= HandleDialogueStarted;
			}
			if (m_View != null)
			{
				m_View.CanvasGroup.DOKill();
				m_View.EmojiRenderer.DOKill();
			}
		}
	}
}
