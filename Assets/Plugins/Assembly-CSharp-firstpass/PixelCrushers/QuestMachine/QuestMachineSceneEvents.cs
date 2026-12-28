using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestMachineSceneEvents : MonoBehaviour
	{
		[HelpBox("Do not remove this GameObject. It contains UnityEvents referenced by Quest Machine quest actions. This GameObject should not be a child of the Dialogue Manager or marked as Don't Destroy On Load.", HelpBoxMessageType.Info)]
		public List<QuestMachineSceneEvent> sceneEvents = new List<QuestMachineSceneEvent>();

		private static List<QuestMachineSceneEvents> m_sceneInstances = new List<QuestMachineSceneEvents>();

		private void Awake()
		{
			RegisterInstance();
		}

		private void Start()
		{
			RegisterInstance();
		}

		private void OnDestroy()
		{
			m_sceneInstances.Remove(this);
		}

		private void RegisterInstance()
		{
			if (!m_sceneInstances.Contains(this))
			{
				m_sceneInstances.Add(this);
			}
		}

		public static int AddNewSceneEvent(out string guid, QuestMachineSceneEvents sceneInstanceToUse = null)
		{
			guid = string.Empty;
			if (Application.isPlaying)
			{
				return -1;
			}
			if (sceneInstanceToUse == null)
			{
				sceneInstanceToUse = GameObjectUtility.FindFirstObjectByType<QuestMachineSceneEvents>();
			}
			if (sceneInstanceToUse == null)
			{
				return -1;
			}
			guid = Guid.NewGuid().ToString();
			QuestMachineSceneEvent questMachineSceneEvent = new QuestMachineSceneEvent();
			questMachineSceneEvent.guid = guid;
			sceneInstanceToUse.sceneEvents.Add(questMachineSceneEvent);
			return sceneInstanceToUse.sceneEvents.Count - 1;
		}

		public static void RemoveSceneEvent(string guid, QuestMachineSceneEvents sceneInstanceToUse = null)
		{
			if (Application.isPlaying)
			{
				return;
			}
			if (sceneInstanceToUse != null)
			{
				sceneInstanceToUse.sceneEvents.RemoveAll((QuestMachineSceneEvent x) => x.guid == guid);
				return;
			}
			QuestMachineSceneEvents[] array = GameObjectUtility.FindObjectsByType<QuestMachineSceneEvents>();
			for (int num = 0; num < array.Length; num++)
			{
				array[num].sceneEvents.RemoveAll((QuestMachineSceneEvent x) => x.guid == guid);
			}
		}

		public static QuestMachineSceneEvent GetSceneEvent(string guid)
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			foreach (QuestMachineSceneEvents sceneInstance in m_sceneInstances)
			{
				if (!(sceneInstance == null) && sceneInstance.sceneEvents != null)
				{
					QuestMachineSceneEvent questMachineSceneEvent = sceneInstance.sceneEvents.Find((QuestMachineSceneEvent x) => x.guid == guid);
					if (questMachineSceneEvent != null)
					{
						return questMachineSceneEvent;
					}
				}
			}
			return null;
		}

		public static int GetSceneEventIndex(string guid)
		{
			if (!Application.isPlaying)
			{
				return -1;
			}
			foreach (QuestMachineSceneEvents sceneInstance in m_sceneInstances)
			{
				if (!(sceneInstance == null) && sceneInstance.sceneEvents != null)
				{
					int num = sceneInstance.sceneEvents.FindIndex((QuestMachineSceneEvent x) => x.guid == guid);
					if (num != -1)
					{
						return num;
					}
				}
			}
			return -1;
		}

		public static int GetSceneEventIndex(string guid, QuestMachineSceneEvents instance)
		{
			if (instance == null)
			{
				return -1;
			}
			return instance.sceneEvents.FindIndex((QuestMachineSceneEvent x) => x.guid == guid);
		}
	}
}
