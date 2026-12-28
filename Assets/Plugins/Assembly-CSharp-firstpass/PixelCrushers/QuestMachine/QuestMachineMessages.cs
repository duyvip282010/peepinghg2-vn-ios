using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public static class QuestMachineMessages
	{
		public const string QuestStateChangedMessage = "Quest State Changed";

		public const string QuestTrackToggleChangedMessage = "Quest Track Toggle Changed";

		public const string QuestAbandonedMessage = "Quest Abandoned";

		public const string CheckOfferConditionsMessage = "Check Offer Conditions";

		public const string QuestCounterChangedMessage = "Quest Counter Changed";

		public const string SetQuestCounterMessage = "Set Quest Counter";

		public const string TimerTickMessage = "Timer Tick";

		public const string IncrementQuestCounterMessage = "Increment Quest Counter";

		public const string SetIndicatorStateMessage = "Set Indicator State";

		public const string RefreshIndicatorMessage = "Refresh Indicator";

		public const string RefreshUIsMessage = "Refresh UIs";

		public const string QuestAlertMessage = "Quest Alert";

		public const string GreetMessage = "Greet";

		public const string GreetedMessage = "Greeted";

		public const string DiscussQuestMessage = "Discuss Quest";

		public const string DiscussedQuestMessage = "Discussed Quest";

		public const string StartSpawnerMessage = "Start Spawner";

		public const string StopSpawnerMessage = "Stop Spawner";

		public const string DespawnSpawnerMessage = "Despawn Spawner";

		public const string GroupButtonClickedMessage = "Group Button Clicked";

		public static void QuestStateChanged(object sender, StringField questID, QuestState state)
		{
			MessageSystem.SendMessage(sender, "Quest State Changed", questID, null, state);
		}

		public static void QuestNodeStateChanged(object sender, StringField questID, StringField questNodeID, QuestNodeState state)
		{
			MessageSystem.SendMessage(sender, "Quest State Changed", questID, questNodeID, state);
		}

		public static void QuestTrackToggleChanged(object sender, StringField questID, bool state)
		{
			MessageSystem.SendMessage(sender, "Quest Track Toggle Changed", questID, state);
		}

		public static void QuestAbandoned(object sender, StringField questID)
		{
			MessageSystem.SendMessage(sender, "Quest Abandoned", questID);
		}

		public static void QuestCounterChanged(object sender, StringField questID, StringField counterName, int counterValue)
		{
			MessageSystem.SendMessage(sender, "Quest Counter Changed", questID, counterName, counterValue);
		}

		public static void SetQuestCounter(object sender, StringField questID, StringField counterName, int counterValue)
		{
			MessageSystem.SendMessage(sender, "Set Quest Counter", questID, counterName, counterValue);
		}

		public static void IncrementQuestCounter(object sender, StringField questID, StringField counterName, int amount)
		{
			MessageSystem.SendMessage(sender, "Increment Quest Counter", questID, counterName, amount);
		}

		public static void SetIndicatorState(object sender, StringField entityID, StringField questID, QuestIndicatorState state)
		{
			MessageSystem.SendMessageWithTarget(sender, entityID, "Set Indicator State", questID, state);
		}

		public static void RefreshIndicator(object sender, StringField entityID)
		{
			MessageSystem.SendMessageWithTarget(sender, entityID, "Refresh Indicator", entityID);
		}

		public static void RefreshIndicators(object sender)
		{
			RefreshIndicator(sender, null);
		}

		public static void RefreshUIs(object sender)
		{
			MessageSystem.SendMessage(sender, "Refresh UIs", string.Empty);
		}

		public static void QuestAlert(object sender, StringField questID, List<QuestContent> contents)
		{
			MessageSystem.SendMessage(sender, "Quest Alert", questID, contents);
		}

		public static void Greet(object sender, object target, StringField targetID)
		{
			MessageSystem.SendMessageWithTarget(sender, target, "Greet", targetID);
		}

		public static void Greeted(object sender, object target, StringField targetID)
		{
			MessageSystem.SendMessageWithTarget(sender, target, "Greeted", targetID);
		}

		public static void DiscussQuest(object sender, object target, StringField targetID, StringField questID)
		{
			MessageSystem.SendMessageWithTarget(sender, target, "Discuss Quest", questID, targetID);
		}

		public static void DiscussedQuest(object sender, object target, StringField targetID, StringField questID)
		{
			MessageSystem.SendMessageWithTarget(sender, target, "Discussed Quest", questID, targetID);
		}

		public static void StartSpawner(StringField spawnerName)
		{
			MessageSystem.SendMessage(QuestMachineConfiguration.instance, "Start Spawner", spawnerName);
		}

		public static void StopSpawner(StringField spawnerName)
		{
			MessageSystem.SendMessage(QuestMachineConfiguration.instance, "Stop Spawner", spawnerName);
		}

		public static void DespawnSpawner(StringField spawnerName)
		{
			MessageSystem.SendMessage(QuestMachineConfiguration.instance, "Despawn Spawner", spawnerName);
		}

		public static void SendCompositeMessage(object sender, string message)
		{
			if (!string.IsNullOrEmpty(message))
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: Sending to Message System: '" + message, sender as UnityEngine.Object);
				}
				MessageSystem.SendCompositeMessage(sender, message);
			}
		}

		public static string ArgToString(object arg)
		{
			Type type = arg?.GetType();
			if (type == typeof(StringField))
			{
				return StringField.GetStringValue(arg as StringField);
			}
			if (type == typeof(string))
			{
				return (string)arg;
			}
			if (arg == null)
			{
				return string.Empty;
			}
			return arg.ToString();
		}

		public static int ArgToInt(object arg)
		{
			if (arg == null || !(arg.GetType() == typeof(int)))
			{
				return -1;
			}
			return (int)arg;
		}

		public static bool IsRequiredID(object obj, string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				return object.Equals(GetID(obj), id);
			}
			return true;
		}

		public static StringField GetID(object obj, StringField defaultID = null)
		{
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				IdentifiableQuestListContainer componentInChildren = gameObject.GetComponentInChildren<IdentifiableQuestListContainer>();
				if (componentInChildren != null)
				{
					return componentInChildren.id;
				}
				QuestEntity componentInChildren2 = gameObject.GetComponentInChildren<QuestEntity>();
				if (componentInChildren2 != null)
				{
					return componentInChildren2.id;
				}
				IQuestMachineID componentInChildren3 = gameObject.GetComponentInChildren<IQuestMachineID>();
				if (componentInChildren3 != null)
				{
					return componentInChildren3.id;
				}
				componentInChildren = gameObject.GetComponentInParent<IdentifiableQuestListContainer>();
				if (componentInChildren != null)
				{
					return componentInChildren.id;
				}
				componentInChildren2 = gameObject.GetComponentInParent<QuestEntity>();
				if (componentInChildren2 != null)
				{
					return componentInChildren2.id;
				}
				componentInChildren3 = gameObject.GetComponentInParent<IQuestMachineID>();
				if (componentInChildren3 != null)
				{
					return componentInChildren3.id;
				}
			}
			else
			{
				if (obj is IdentifiableQuestListContainer)
				{
					return (obj as IdentifiableQuestListContainer).id;
				}
				if (obj is QuestEntity)
				{
					return (obj as QuestEntity).id;
				}
				if (obj is IQuestMachineID)
				{
					return (obj as IQuestMachineID).id;
				}
				if (obj is StringField)
				{
					return obj as StringField;
				}
				if (obj != null && obj.GetType() == typeof(string))
				{
					return new StringField((string)obj);
				}
			}
			return defaultID;
		}

		public static StringField GetDisplayName(object obj, StringField defaultDisplayName = null)
		{
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				IdentifiableQuestListContainer componentInChildren = gameObject.GetComponentInChildren<IdentifiableQuestListContainer>();
				if (componentInChildren != null)
				{
					return componentInChildren.displayName;
				}
				QuestEntity componentInChildren2 = gameObject.GetComponentInChildren<QuestEntity>();
				if (componentInChildren2 != null)
				{
					return componentInChildren2.displayName;
				}
				IQuestMachineID componentInChildren3 = gameObject.GetComponentInChildren<IQuestMachineID>();
				if (componentInChildren3 != null)
				{
					return componentInChildren3.displayName;
				}
				componentInChildren = gameObject.GetComponentInParent<IdentifiableQuestListContainer>();
				if (componentInChildren != null)
				{
					return componentInChildren.displayName;
				}
				componentInChildren2 = gameObject.GetComponentInParent<QuestEntity>();
				if (componentInChildren2 != null)
				{
					return componentInChildren2.displayName;
				}
				componentInChildren3 = gameObject.GetComponentInParent<IQuestMachineID>();
				if (componentInChildren3 != null)
				{
					return componentInChildren3.displayName;
				}
			}
			else
			{
				if (obj is IdentifiableQuestListContainer)
				{
					return (obj as IdentifiableQuestListContainer).displayName;
				}
				if (obj is QuestEntity)
				{
					return (obj as QuestEntity).displayName;
				}
				if (obj is IQuestMachineID)
				{
					return (obj as IQuestMachineID).displayName;
				}
				if (obj is StringField)
				{
					return obj as StringField;
				}
				if (obj != null && obj.GetType() == typeof(string))
				{
					return new StringField((string)obj);
				}
			}
			return defaultDisplayName;
		}

		public static GameObject FindGameObjectWithID(StringField id)
		{
			if (!StringField.IsNullOrEmpty(id))
			{
				return FindGameObjectWithID(id.value);
			}
			return null;
		}

		public static GameObject FindGameObjectWithID(string id)
		{
			IdentifiableQuestListContainer questListContainer = QuestMachine.GetQuestListContainer(id);
			if (questListContainer != null)
			{
				return questListContainer.gameObject;
			}
			MonoBehaviour[] array = GameObjectUtility.FindObjectsByType<MonoBehaviour>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is IQuestMachineID questMachineID && object.Equals(questMachineID.id, id))
				{
					return array[i].gameObject;
				}
			}
			return GameObject.Find(id);
		}
	}
}
