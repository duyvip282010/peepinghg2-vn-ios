using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public static class QuestMachine
	{
		private static bool m_debug;

		private static bool m_allowExceptions;

		private static bool m_isLoadingGame = false;

		private static Dictionary<string, IdentifiableQuestListContainer> m_questListContainers = new Dictionary<string, IdentifiableQuestListContainer>();

		private static Dictionary<string, Quest> m_questAssets = new Dictionary<string, Quest>();

		private static Dictionary<string, List<Quest>> m_questInstances = new Dictionary<string, List<Quest>>();

		private static Dictionary<string, Sprite> m_images = new Dictionary<string, Sprite>();

		private static Dictionary<string, AudioClip> m_audioClips = new Dictionary<string, AudioClip>();

		private static Dictionary<EntityType, List<DriveValue>> m_runtimeDriveValues = new Dictionary<EntityType, List<DriveValue>>();

		public static TextTable textTable => GlobalTextTable.textTable;

		public static IQuestDialogueUI defaultQuestDialogueUI { get; set; }

		public static IQuestJournalUI defaultQuestJournalUI { get; set; }

		public static IQuestAlertUI defaultQuestAlertUI { get; set; }

		public static IQuestHUD defaultQuestHUD { get; set; }

		public static CompletedQuestGlobalDialogueMode completedQuestDialogueMode { get; set; }

		public static bool prettyPrintJson { get; set; }

		public static bool debug
		{
			get
			{
				if (m_debug)
				{
					return Debug.isDebugBuild;
				}
				return false;
			}
			set
			{
				m_debug = value;
			}
		}

		public static bool allowExceptions
		{
			get
			{
				if (m_allowExceptions)
				{
					return Debug.isDebugBuild;
				}
				return false;
			}
			set
			{
				m_allowExceptions = value;
			}
		}

		public static bool isLoadingGame
		{
			get
			{
				return m_isLoadingGame;
			}
			set
			{
				m_isLoadingGame = value;
			}
		}

		private static Dictionary<string, Quest> questAssets => m_questAssets;

		private static Dictionary<string, List<Quest>> questInstances => m_questInstances;

		private static Dictionary<string, Sprite> images => m_images;

		private static Dictionary<string, AudioClip> audioClips => m_audioClips;

		public static void RegisterQuestListContainer(IdentifiableQuestListContainer qlc)
		{
			if (!(qlc == null))
			{
				string stringValue = StringField.GetStringValue(qlc.id);
				if (m_questListContainers.ContainsKey(stringValue))
				{
					Debug.LogWarning("Quest Machine: A QuestListContainer with id '" + stringValue + "' is already registered. Can't register " + qlc, qlc);
				}
				else
				{
					m_questListContainers.Add(stringValue, qlc);
				}
			}
		}

		public static void UnregisterQuestListContainer(IdentifiableQuestListContainer qlc)
		{
			if (!(qlc == null))
			{
				string stringValue = StringField.GetStringValue(qlc.id);
				if (m_questListContainers.ContainsKey(stringValue))
				{
					m_questListContainers.Remove(stringValue);
				}
			}
		}

		public static IdentifiableQuestListContainer GetQuestListContainer(string id)
		{
			if (string.IsNullOrEmpty(id) || !m_questListContainers.ContainsKey(id))
			{
				return null;
			}
			return m_questListContainers[id];
		}

		public static IdentifiableQuestListContainer GetQuestListContainer(StringField id)
		{
			return GetQuestListContainer(StringField.GetStringValue(id));
		}

		public static QuestJournal GetQuestJournal(string id)
		{
			foreach (KeyValuePair<string, IdentifiableQuestListContainer> questListContainer in m_questListContainers)
			{
				QuestJournal questJournal = questListContainer.Value as QuestJournal;
				if (questJournal != null && (string.IsNullOrEmpty(id) || string.Equals(id, questListContainer.Key)))
				{
					return questJournal;
				}
			}
			return GameObjectUtility.FindFirstObjectByType<QuestJournal>();
		}

		public static QuestJournal GetQuestJournal(StringField id)
		{
			return GetQuestJournal(StringField.GetStringValue(id));
		}

		public static QuestJournal GetQuestJournal()
		{
			return GetQuestJournal(string.Empty);
		}

		public static Dictionary<string, IdentifiableQuestListContainer> GetAllQuestListContainers()
		{
			return m_questListContainers;
		}

		public static Quest GiveQuest(StringField questID)
		{
			return GiveQuestToQuester(questID, StringField.empty);
		}

		public static Quest GiveQuest(string questID)
		{
			return GiveQuestToQuester(questID, string.Empty);
		}

		public static Quest GiveQuest(Quest quest)
		{
			return GiveQuestToQuester(quest, string.Empty);
		}

		public static Quest GiveQuestToQuester(StringField questID, StringField questerID)
		{
			return GiveQuestToQuester(StringField.GetStringValue(questID), StringField.GetStringValue(questerID));
		}

		public static Quest GiveQuestToQuester(Quest quest, StringField questerID)
		{
			return GiveQuestToQuester(quest, GetQuestJournal(questerID));
		}

		public static Quest GiveQuestToQuester(Quest quest, string questerID)
		{
			return GiveQuestToQuester(quest, GetQuestJournal(questerID));
		}

		public static Quest GiveQuestToQuester(string questID, string questerID)
		{
			return GiveQuestToQuester(GetQuestAsset(questID), GetQuestJournal(questerID));
		}

		public static Quest GiveQuestToQuester(Quest quest, QuestJournal questJournal)
		{
			if (quest == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: GiveQuestToQuester() quest is null.");
				}
				return null;
			}
			if (questJournal == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: GiveQuestToQuester() quest journal is null.");
				}
				return null;
			}
			if (quest.isAsset)
			{
				quest = quest.Clone();
			}
			QuestParticipantTextInfo questerTextInfo = new QuestParticipantTextInfo(questJournal.id, questJournal.displayName, questJournal.image, null);
			quest.AssignQuester(questerTextInfo);
			quest.timesAccepted = 1;
			questJournal.deletedStaticQuests.Remove(StringField.GetStringValue(quest.id));
			questJournal.AddQuest(quest);
			quest.SetState(QuestState.Active);
			QuestMachineMessages.RefreshIndicators(quest);
			return quest;
		}

		private static string GetQuestKey(Quest quest)
		{
			if (quest == null)
			{
				return null;
			}
			if (!StringField.IsNullOrEmpty(quest.id))
			{
				return StringField.GetStringValue(quest.id);
			}
			return quest.GetInstanceID().ToString();
		}

		public static void RegisterQuestAsset(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			if (!quest.isAsset)
			{
				Debug.LogWarning("Quest Machine: " + quest.name + " ('" + quest.id?.ToString() + "') is not an asset. Not registering it in Quest Machine's asset list.");
				return;
			}
			string questKey = GetQuestKey(quest);
			if (debug)
			{
				Debug.Log("Quest Machine: Registering quest asset '" + quest.id?.ToString() + "'.", quest);
			}
			if (string.IsNullOrEmpty(questKey) && debug)
			{
				Debug.LogWarning("Quest Machine: " + quest.name + " ID is blank. This may affect registration with Quest Machine.", quest);
			}
			questAssets[questKey] = quest;
			RegisterQuestMedia(quest);
		}

		public static void UnregisterQuestAsset(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			string questKey = GetQuestKey(quest);
			if (questAssets.ContainsKey(questKey))
			{
				if (debug)
				{
					Debug.Log("Quest Machine: Unregistering quest asset '" + quest.id?.ToString() + "'.", quest);
				}
				questAssets.Remove(questKey);
			}
		}

		public static void UnregisterAllQuestAssets()
		{
			if (debug)
			{
				Debug.Log("Quest Machine: Unregistering all quests.");
			}
			questAssets.Clear();
		}

		public static Quest GetQuestAsset(string id)
		{
			if (questAssets.ContainsKey(id))
			{
				return questAssets[id];
			}
			if (debug)
			{
				Debug.LogWarning("Quest Machine: A quest asset with ID '" + id + "' is not registered with Quest Machine.");
			}
			return null;
		}

		public static Quest GetQuestAsset(StringField id)
		{
			return GetQuestAsset(StringField.GetStringValue(id));
		}

		public static void RegisterQuestInstance(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			if (quest.isAsset)
			{
				Debug.LogWarning("Quest Machine: " + quest.name + " ('" + quest.id?.ToString() + "') is an asset. Not registering it in Quest Machine's instance list.");
				return;
			}
			string questKey = GetQuestKey(quest);
			if (debug)
			{
				Debug.Log("Quest Machine: Registering quest instance '" + quest.id?.ToString() + "'.", quest);
			}
			if (string.IsNullOrEmpty(questKey) && debug)
			{
				Debug.LogWarning("Quest Machine: " + quest.name + " ID is blank. This may affect registration with Quest Machine.", quest);
			}
			if (!questInstances.ContainsKey(questKey))
			{
				questInstances.Add(questKey, new List<Quest>());
			}
			questInstances[questKey].Insert(0, quest);
			RegisterQuestMedia(quest);
		}

		public static void UnregisterQuestInstance(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			string questKey = GetQuestKey(quest);
			if (questInstances.ContainsKey(questKey))
			{
				questInstances[questKey].Remove(quest);
				if (questInstances[questKey].Count == 0)
				{
					questInstances.Remove(questKey);
				}
			}
		}

		public static void UnregisterAllQuestInstances()
		{
			questInstances.Clear();
		}

		public static Quest GetQuestInstance(string questID, string questerID)
		{
			QuestJournal questJournal = GetQuestJournal(questerID);
			if (questJournal != null)
			{
				Quest quest = questJournal.FindQuest(questID);
				if (quest != null)
				{
					return quest;
				}
			}
			bool flag = string.IsNullOrEmpty(questerID);
			if (questInstances.ContainsKey(questID) && questInstances[questID].Count > 0)
			{
				List<Quest> list = questInstances[questID];
				for (int i = 0; i < list.Count; i++)
				{
					Quest quest2 = list[i];
					if (!(quest2 == null) && (flag || string.Equals(questerID, quest2.questerID)))
					{
						return quest2;
					}
				}
			}
			if (debug)
			{
				Debug.LogWarning("Quest Machine: A quest instance with ID '" + questID + "' is not registered with Quest Machine.");
			}
			return null;
		}

		public static Quest GetQuestInstance(string id)
		{
			return GetQuestInstance(id, string.Empty);
		}

		public static Quest GetQuestInstance(StringField id, StringField questerID)
		{
			return GetQuestInstance(StringField.GetStringValue(id), StringField.GetStringValue(questerID));
		}

		public static Quest GetQuestInstance(StringField id)
		{
			return GetQuestInstance(id, StringField.empty);
		}

		public static Dictionary<string, List<Quest>> GetAllQuestInstances()
		{
			return questInstances;
		}

		private static void RegisterQuestMedia(Quest quest)
		{
			if (quest == null || quest.nodeList == null)
			{
				return;
			}
			RegisterImage(quest.icon);
			RegisterMediaInContentList(quest.offerContentList);
			RegisterMediaInContentList(quest.offerConditionsUnmetContentList);
			RegisterMediaInStateInfoList(quest.stateInfoList);
			for (int i = 0; i < quest.nodeList.Count; i++)
			{
				if (quest.nodeList[i] != null)
				{
					RegisterMediaInStateInfoList(quest.nodeList[i].stateInfoList);
				}
			}
		}

		private static void RegisterMediaInStateInfoList(List<QuestStateInfo> stateInfoList)
		{
			if (stateInfoList != null)
			{
				for (int i = 0; i < stateInfoList.Count; i++)
				{
					RegisterMediaInStateInfo(stateInfoList[i]);
				}
			}
		}

		private static void RegisterMediaInStateInfo(QuestStateInfo stateInfo)
		{
			if (stateInfo == null || stateInfo.categorizedContentList == null)
			{
				return;
			}
			for (int i = 0; i < stateInfo.categorizedContentList.Count; i++)
			{
				if (stateInfo.categorizedContentList[i] != null)
				{
					RegisterMediaInContentList(stateInfo.categorizedContentList[i].contentList);
				}
				if (stateInfo.actionList != null)
				{
					RegisterMediaInActionList(stateInfo.actionList);
				}
			}
		}

		private static void RegisterMediaInContentList(List<QuestContent> contentList)
		{
			if (contentList == null)
			{
				return;
			}
			for (int i = 0; i < contentList.Count; i++)
			{
				QuestContent questContent = contentList[i];
				if (!(questContent == null))
				{
					RegisterImages(questContent.GetImages());
					RegisterAudioClips(questContent.GetAudioClips());
				}
			}
		}

		private static void RegisterMediaInActionList(List<QuestAction> actionList)
		{
			if (actionList == null)
			{
				return;
			}
			for (int i = 0; i < actionList.Count; i++)
			{
				QuestAction questAction = actionList[i];
				if (!(questAction == null))
				{
					RegisterImages(questAction.GetImages());
					RegisterAudioClips(questAction.GetAudioClips());
				}
			}
		}

		private static void RegisterImages(Sprite[] images)
		{
			if (images != null)
			{
				for (int i = 0; i < images.Length; i++)
				{
					RegisterImage(images[i]);
				}
			}
		}

		private static void RegisterAudioClips(AudioClip[] audioClips)
		{
			if (audioClips != null)
			{
				for (int i = 0; i < audioClips.Length; i++)
				{
					RegisterAudioClip(audioClips[i]);
				}
			}
		}

		public static void RegisterImage(Sprite image)
		{
			if (!(image == null))
			{
				string name = image.name;
				if (images.ContainsKey(name))
				{
					images[name] = image;
				}
				else
				{
					images.Add(name, image);
				}
			}
		}

		public static void RegisterAudioClip(AudioClip audioClip)
		{
			if (!(audioClip == null))
			{
				string name = audioClip.name;
				if (audioClips.ContainsKey(name))
				{
					audioClips[name] = audioClip;
				}
				else
				{
					audioClips.Add(name, audioClip);
				}
			}
		}

		public static Sprite GetImage(string imageName)
		{
			Sprite obj = ((!string.IsNullOrEmpty(imageName) && images.ContainsKey(imageName)) ? images[imageName] : null);
			if (obj == null)
			{
				_ = Application.isPlaying;
			}
			return obj;
		}

		public static string GetImagePath(Sprite image)
		{
			if (!(image != null))
			{
				return string.Empty;
			}
			return image.name;
		}

		public static AudioClip GetAudioClip(string audioClipName)
		{
			AudioClip obj = ((!string.IsNullOrEmpty(audioClipName) && audioClips.ContainsKey(audioClipName)) ? audioClips[audioClipName] : null);
			if (obj == null)
			{
				_ = Application.isPlaying;
			}
			return obj;
		}

		public static string GetAudioClipPath(AudioClip audioClip)
		{
			if (!(audioClip != null))
			{
				return string.Empty;
			}
			return audioClip.name;
		}

		public static QuestCounter GetQuestCounter(string questID, string counterName, string questerID = null)
		{
			Quest questInstance = GetQuestInstance(questID, questerID);
			if (questInstance == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: GetQuestCounter(" + questID + ", " + counterName + "): Couldn't find a quest with ID '" + questID + "'.");
				}
				return null;
			}
			QuestCounter counter = questInstance.GetCounter(counterName);
			if (counter == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: GetQuestCounter(" + questID + ", " + counterName + "): Couldn't find a counter named '" + counterName + "'.");
				}
				return null;
			}
			return counter;
		}

		public static QuestCounter GetQuestCounter(StringField questID, StringField counterName, StringField questerID = null)
		{
			return GetQuestCounter(StringField.GetStringValue(questID), StringField.GetStringValue(counterName), (questerID != null) ? StringField.GetStringValue(questerID) : null);
		}

		public static QuestState GetQuestState(string questID, string questerID = null)
		{
			Quest questInstance = GetQuestInstance(questID, questerID);
			if (questInstance == null)
			{
				return QuestState.WaitingToStart;
			}
			return questInstance.GetState();
		}

		public static QuestState GetQuestState(StringField questID)
		{
			return GetQuestState(StringField.GetStringValue(questID));
		}

		public static void SetQuestState(string questID, QuestState state, string questerID = null)
		{
			Quest questInstance = GetQuestInstance(questID, questerID);
			if (questInstance == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: SetQuestState(" + questID + ", " + state.ToString() + "): Couldn't find a quest with ID '" + questID + "'.");
				}
			}
			else
			{
				questInstance.SetState(state);
			}
		}

		public static void SetQuestState(StringField questID, QuestState state, string questerID = null)
		{
			SetQuestState(StringField.GetStringValue(questID), state, questerID);
		}

		public static QuestNodeState GetQuestNodeState(string questID, string questNodeID, string questerID = null)
		{
			Quest questInstance = GetQuestInstance(questID, questerID);
			if (questInstance == null)
			{
				return QuestNodeState.Inactive;
			}
			QuestNode node = questInstance.GetNode(questNodeID);
			if (node == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: GetQuestNodeState(" + questID + ", " + questNodeID + "): Quest doesn't have a node with ID '" + questNodeID + "'.");
				}
				return QuestNodeState.Inactive;
			}
			return node.GetState();
		}

		public static QuestNodeState GetQuestNodeState(StringField questID, StringField questNodeID, string questerID = null)
		{
			return GetQuestNodeState(StringField.GetStringValue(questID), StringField.GetStringValue(questNodeID), questerID);
		}

		public static void SetQuestNodeState(string questID, string questNodeID, QuestNodeState state, string questerID = null)
		{
			Quest questInstance = GetQuestInstance(questID, questerID);
			if (questInstance == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: SetQuestNodeState(" + questID + ", " + questNodeID + ", " + state.ToString() + "): Couldn't find a quest with ID '" + questID + "'.");
				}
				return;
			}
			QuestNode node = questInstance.GetNode(questNodeID);
			if (node == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: SetQuestNodeState(" + questID + ", " + questNodeID + ", " + state.ToString() + "): Quest doesn't have a node with ID '" + questNodeID + "'.");
				}
			}
			else
			{
				node.SetState(state);
			}
		}

		public static void SetQuestNodeState(StringField questID, StringField questNodeID, QuestNodeState state, string questerID = null)
		{
			SetQuestNodeState(StringField.GetStringValue(questID), StringField.GetStringValue(questNodeID), state, questerID);
		}

		public static List<DriveValue> GetRuntimeDriveValues(EntityType entityType)
		{
			if (entityType == null)
			{
				return null;
			}
			if (!m_runtimeDriveValues.TryGetValue(entityType, out var value))
			{
				value = new List<DriveValue>();
				for (int i = 0; i < entityType.originalDriveValues.Count; i++)
				{
					value.Add(new DriveValue(entityType.originalDriveValues[i]));
				}
				m_runtimeDriveValues[entityType] = value;
			}
			return value;
		}

		public static void SetRuntimeDriveValues(EntityType entityType, List<DriveValue> runtimeDriveValues)
		{
			if (!(entityType == null))
			{
				m_runtimeDriveValues[entityType] = runtimeDriveValues;
			}
		}
	}
}
