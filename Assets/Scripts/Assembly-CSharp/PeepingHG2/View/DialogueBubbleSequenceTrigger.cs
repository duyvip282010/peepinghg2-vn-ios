using System.Collections;
using System.Collections.Generic;
using Common.Utilities;
using LuXuan.DialogueSystem;
using PeepingHG2.Manager;
using PeepingHG2.ScriptableObjects;
using UnityEngine;

namespace PeepingHG2.View
{
	public class DialogueBubbleSequenceTrigger : MonoBehaviour
	{
		[Header("Settings")]
		[SerializeField]
		private DialogueActorId m_ActorId = new DialogueActorId();

		[SerializeField]
		private DialogueBubbleConfig m_Config;

		[Header("Options")]
		[SerializeField]
		private bool m_StopOnDisable = true;

		[Header("監視器紅點")]
		[Tooltip("這組泡泡可以從哪幾台監視器看到（MonitorId）。留空＝不算進監視器紅點。\n改完要重建監視器內容索引（窺視/監視器/重建紅點內容索引）。")]
		[SerializeField]
		private List<string> m_MonitorIds = new List<string>();

		private Coroutine m_WaitForReadyRoutine;

		private bool m_IsHeldByCondition;

		public DialogueActorId ActorId => m_ActorId;

		public DialogueBubbleConfig Config => m_Config;

		public IReadOnlyList<string> MonitorIds => m_MonitorIds;

		private bool IsReadyToShow
		{
			get
			{
				if (DialogueBubbleManager.IsGameReady)
				{
					if (m_Config.HasRequiredConditions)
					{
						return Singleton<PPMainApplication>.Instance.IsReloadComplete;
					}
					return true;
				}
				return false;
			}
		}

		private void OnEnable()
		{
			if (!(Singleton<DialogueBubbleManager>.Instance == null) && !(m_Config == null) && !DialogueActorId.IsNullOrEmpty(m_ActorId))
			{
				m_IsHeldByCondition = m_Config.HasRequiredConditions;
				if (IsReadyToShow)
				{
					TryShowBubble();
				}
				else
				{
					m_WaitForReadyRoutine = StartCoroutine(ShowBubbleWhenReady());
				}
			}
		}

		private IEnumerator ShowBubbleWhenReady()
		{
			while (!IsReadyToShow)
			{
				yield return null;
			}
			m_WaitForReadyRoutine = null;
			if (Singleton<DialogueBubbleManager>.Instance != null)
			{
				TryShowBubble();
			}
		}

		private void TryShowBubble()
		{
			if (DialogueBubbleManager.AreConditionsMet(m_Config))
			{
				m_IsHeldByCondition = false;
				Singleton<DialogueBubbleManager>.Instance.ShowBubble(m_ActorId.Id, m_Config);
			}
		}

		private void OnDisable()
		{
			if (m_WaitForReadyRoutine != null)
			{
				StopCoroutine(m_WaitForReadyRoutine);
				m_WaitForReadyRoutine = null;
			}
			bool isHeldByCondition = m_IsHeldByCondition;
			m_IsHeldByCondition = false;
			if (!isHeldByCondition && m_StopOnDisable && Singleton<DialogueBubbleManager>.Instance != null && !DialogueActorId.IsNullOrEmpty(m_ActorId))
			{
				Singleton<DialogueBubbleManager>.Instance.StopBubble(m_ActorId.Id);
			}
		}
	}
}
