using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestTimerManager : MonoBehaviour
	{
		private static QuestTimerManager s_instance;

		private List<IQuestTimer> m_timers = new List<IQuestTimer>();

		private static QuestTimerManager instance
		{
			get
			{
				if (s_instance == null)
				{
					CreateInstance();
				}
				return s_instance;
			}
		}

		private static QuestTimerManager CreateInstance()
		{
			if (QuestMachineConfiguration.isQuitting)
			{
				return null;
			}
			GameObject gameObject = ((QuestMachineConfiguration.instance != null) ? QuestMachineConfiguration.instance.gameObject : new GameObject("Quest Timer Manager"));
			return gameObject.GetComponent<QuestTimerManager>() ?? gameObject.AddComponent<QuestTimerManager>();
		}

		public static void RegisterTimer(IQuestTimer timer)
		{
			if (Application.isPlaying && !QuestMachineConfiguration.isQuitting)
			{
				instance.Register(timer);
			}
		}

		public static void UnregisterTimer(IQuestTimer timer)
		{
			if (Application.isPlaying && !QuestMachineConfiguration.isQuitting)
			{
				instance.Unregister(timer);
			}
		}

		private void Awake()
		{
			s_instance = this;
		}

		public void Register(IQuestTimer timer)
		{
			if (timer != null && !m_timers.Contains(timer))
			{
				m_timers.Add(timer);
				if (m_timers.Count == 1)
				{
					StartCoroutine(TimerCoroutine());
				}
			}
		}

		public void Unregister(IQuestTimer timer)
		{
			if (timer != null && m_timers.Contains(timer))
			{
				m_timers.Remove(timer);
				if (m_timers.Count <= 0)
				{
					StopAllCoroutines();
				}
			}
		}

		private IEnumerator TimerCoroutine()
		{
			WaitForSeconds oneSecond = new WaitForSeconds(1f);
			while (true)
			{
				yield return oneSecond;
				Tick();
			}
		}

		public void Tick()
		{
			for (int i = 0; i < m_timers.Count; i++)
			{
				if (m_timers[i] == null)
				{
					continue;
				}
				if (QuestMachine.allowExceptions)
				{
					m_timers[i].Tick();
					continue;
				}
				try
				{
					m_timers[i].Tick();
				}
				catch (Exception ex)
				{
					if (Debug.isDebugBuild)
					{
						Debug.LogError(ex.Message);
					}
				}
			}
		}
	}
}
