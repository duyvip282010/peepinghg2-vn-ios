using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.ScriptableObjects;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class DialogueBubbleManager : Singleton<DialogueBubbleManager>
	{
		[SerializeField]
		private DialogueBubbleController m_Prefab;

		[SerializeField]
		private int m_InitialPoolSize = 5;

		[SerializeField]
		private Transform m_PoolParent;

		private Queue<DialogueBubbleController> m_Pool = new Queue<DialogueBubbleController>();

		private Dictionary<string, DialogueBubbleController> m_ActiveBubbles = new Dictionary<string, DialogueBubbleController>();

		public static bool IsGameReady
		{
			get
			{
				if (Singleton<PPSceneFinder>.Instance != null && Singleton<PPMainApplication>.Instance != null)
				{
					return Singleton<PPMainApplication>.Instance.InteractableManager != null;
				}
				return false;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (m_PoolParent == null)
			{
				m_PoolParent = new GameObject("TextBubblePool").transform;
				m_PoolParent.SetParent(transform);
			}
			InitializePool();
		}

		private void InitializePool()
		{
			for (int i = 0; i < m_InitialPoolSize; i++)
			{
				DialogueBubbleController dialogueBubbleController = CreateNewInstance();
				dialogueBubbleController.gameObject.SetActive(value: false);
				m_Pool.Enqueue(dialogueBubbleController);
			}
		}

		private DialogueBubbleController CreateNewInstance()
		{
			return Object.Instantiate(m_Prefab, m_PoolParent);
		}

		public static bool AreConditionsMet(DialogueBubbleConfig config)
		{
			if (!config.HasRequiredConditions)
			{
				return true;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.StoryManager == null)
			{
				return true;
			}
			foreach (string requiredConditionId in config.RequiredConditionIds)
			{
				if (!string.IsNullOrWhiteSpace(requiredConditionId) && !instance.StoryManager.HasCompletedConditionId(requiredConditionId))
				{
					return false;
				}
			}
			return true;
		}

		public DialogueBubbleController ShowBubble(string actorId, DialogueBubbleConfig config)
		{
			if (!AreConditionsMet(config))
			{
				return null;
			}
			if (m_ActiveBubbles.TryGetValue(actorId, out var value))
			{
				value.Stop();
			}
			if (DialogueBubbleController.ResolveAnchor(actorId) == null)
			{
				return null;
			}
			DialogueBubbleController dialogueBubbleController = ((m_Pool.Count <= 0) ? CreateNewInstance() : m_Pool.Dequeue());
			m_ActiveBubbles[actorId] = dialogueBubbleController;
			dialogueBubbleController.gameObject.SetActive(value: true);
			dialogueBubbleController.Init(actorId, config);
			return dialogueBubbleController;
		}

		public void ReturnToPool(DialogueBubbleController instance)
		{
			if (m_ActiveBubbles.TryGetValue(instance.ActorId, out var value) && value == instance)
			{
				m_ActiveBubbles.Remove(instance.ActorId);
			}
			if (!m_Pool.Contains(instance))
			{
				instance.gameObject.SetActive(value: false);
				instance.transform.SetParent(m_PoolParent);
				m_Pool.Enqueue(instance);
			}
		}

		public void StopBubble(string actorId)
		{
			if (m_ActiveBubbles.TryGetValue(actorId, out var value))
			{
				value.Stop();
			}
		}
	}
}
