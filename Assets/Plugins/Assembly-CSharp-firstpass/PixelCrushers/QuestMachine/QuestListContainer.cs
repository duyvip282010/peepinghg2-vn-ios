using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestListContainer : Saver, IMessageHandler
	{
		[Serializable]
		public class SaveData
		{
			public List<string> staticQuestIds = new List<string>();

			public List<ByteData> staticQuestData = new List<ByteData>();

			public List<string> proceduralQuests = new List<string>();

			public List<string> deletedStaticQuests = new List<string>();
		}

		[Tooltip("Forward quest state events to listeners that have registered for events such as questBecameOfferable, questStateChanged, and questNodeStateChanged.")]
		[SerializeField]
		private bool m_forwardEventsToListeners;

		[Tooltip("Include in saved game data.")]
		[SerializeField]
		private bool m_includeInSavedGameData;

		[Tooltip("If quests were added after game was saved, add them to quest list when loading saved game.")]
		[SerializeField]
		private bool m_addNewQuestsSinceSavedGame;

		[Tooltip("The current quest list. At runtime, these are runtime instances of quests.")]
		[SerializeField]
		private List<Quest> m_questList = new List<Quest>();

		[Tooltip("IDs of static quests that have been deleted and shouldn't be instantiated.")]
		[SerializeField]
		private List<string> m_deletedStaticQuests = new List<string>();

		protected Coroutine m_delayedStartupCoroutine;

		protected List<Quest> m_runtimeStartupQueue = new List<Quest>();

		public bool forwardEventsToListeners
		{
			get
			{
				return m_forwardEventsToListeners;
			}
			set
			{
				m_forwardEventsToListeners = value;
			}
		}

		public bool includeInSavedGameData
		{
			get
			{
				return m_includeInSavedGameData;
			}
			set
			{
				m_includeInSavedGameData = value;
			}
		}

		public bool addNewQuestsSinceSavedGame
		{
			get
			{
				return m_addNewQuestsSinceSavedGame;
			}
			set
			{
				m_addNewQuestsSinceSavedGame = value;
			}
		}

		public List<Quest> questList
		{
			get
			{
				return m_questList;
			}
			protected set
			{
				m_questList = value;
			}
		}

		public List<string> deletedStaticQuests
		{
			get
			{
				return m_deletedStaticQuests;
			}
			protected set
			{
				m_deletedStaticQuests = value;
			}
		}

		protected List<Quest> originalQuestList { get; set; }

		public event QuestParameterDelegate questAdded = delegate
		{
		};

		public event QuestParameterDelegate questRemoved = delegate
		{
		};

		public event QuestParameterDelegate questBecameOfferable = delegate
		{
		};

		public event QuestParameterDelegate questStateChanged = delegate
		{
		};

		public event QuestNodeParameterDelegate questNodeStateChanged = delegate
		{
		};

		public override void Reset()
		{
			base.Reset();
			includeInSavedGameData = true;
			saveAcrossSceneChanges = true;
		}

		public override void Awake()
		{
			base.Awake();
			originalQuestList = questList;
		}

		public override void Start()
		{
			InstantiateQuestAssets();
			base.Start();
		}

		public override void OnDestroy()
		{
			DestroyQuestInstances();
			base.OnDestroy();
		}

		protected void InstantiateQuestAssets()
		{
			questList = new List<Quest>();
			AddQuests(originalQuestList, delayStartup: true);
		}

		public void DestroyQuestInstances()
		{
			if (questList != null && questList.Count != 0)
			{
				for (int num = questList.Count - 1; num >= 0; num--)
				{
					DeleteQuest(questList[num]);
				}
			}
		}

		public virtual void ResetToOriginalState()
		{
			DestroyQuestInstances();
			deletedStaticQuests.Clear();
			InstantiateQuestAssets();
		}

		public virtual void AddQuests(List<Quest> listToAdd)
		{
			AddQuests(listToAdd, delayStartup: false);
		}

		public virtual void AddQuests(List<Quest> listToAdd, bool delayStartup)
		{
			if (listToAdd != null)
			{
				for (int i = 0; i < listToAdd.Count; i++)
				{
					AddQuest(listToAdd[i], delayStartup);
				}
			}
		}

		public virtual Quest AddQuest(Quest quest)
		{
			return AddQuest(quest, delayStartup: false);
		}

		public virtual Quest AddQuest(Quest quest, bool delayStartup)
		{
			if (quest == null)
			{
				return null;
			}
			if (deletedStaticQuests.Contains(StringField.GetStringValue(quest.id)))
			{
				return null;
			}
			Quest quest2 = (quest.isAsset ? quest.Clone() : quest);
			if (quest2 == null)
			{
				return null;
			}
			questList.Add(quest2);
			QuestMachine.RegisterQuestInstance(quest2);
			RegisterForQuestEvents(quest2);
			if (delayStartup)
			{
				m_runtimeStartupQueue.Add(quest2);
				if (m_delayedStartupCoroutine == null)
				{
					if (enabled && gameObject.activeInHierarchy)
					{
						m_delayedStartupCoroutine = StartCoroutine(RuntimeStartupAtEndOfFrame());
					}
					else if (QuestMachineConfiguration.instance != null)
					{
						m_delayedStartupCoroutine = QuestMachineConfiguration.instance.StartCoroutine(RuntimeStartupAtEndOfFrame());
					}
				}
			}
			else
			{
				quest2.RuntimeStartup();
			}
			return quest2;
		}

		protected IEnumerator RuntimeStartupAtEndOfFrame()
		{
			bool isLoadingGame = QuestMachine.isLoadingGame;
			yield return new WaitForEndOfFrame();
			try
			{
				bool isLoadingGame2 = QuestMachine.isLoadingGame;
				QuestMachine.isLoadingGame = isLoadingGame;
				for (int i = 0; i < m_runtimeStartupQueue.Count; i++)
				{
					m_runtimeStartupQueue[i].RuntimeStartup();
				}
				QuestMachine.isLoadingGame = isLoadingGame2;
			}
			finally
			{
				m_runtimeStartupQueue.Clear();
				m_delayedStartupCoroutine = null;
			}
		}

		public virtual Quest FindQuest(string questID)
		{
			if (string.IsNullOrEmpty(questID))
			{
				return null;
			}
			for (int i = 0; i < questList.Count; i++)
			{
				Quest quest = questList[i];
				if (!(quest == null) && string.Equals(questID, StringField.GetStringValue(quest.id)))
				{
					return quest;
				}
			}
			return null;
		}

		public virtual Quest FindQuest(StringField questID)
		{
			return FindQuest(StringField.GetStringValue(questID));
		}

		public virtual bool ContainsQuest(string questID)
		{
			return FindQuest(questID) != null;
		}

		public virtual bool ContainsQuest(StringField questID)
		{
			return FindQuest(questID) != null;
		}

		public virtual void DeleteQuest(StringField questID)
		{
			DeleteQuest(FindQuest(questID));
		}

		public virtual void DeleteQuest(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			questList.Remove(quest);
			if (!quest.isProcedurallyGenerated)
			{
				string stringValue = StringField.GetStringValue(quest.id);
				if (!deletedStaticQuests.Contains(stringValue))
				{
					deletedStaticQuests.Add(stringValue);
				}
			}
			UnregisterForQuestEvents(quest);
			QuestMachine.UnregisterQuestInstance(quest);
			Quest.DestroyInstance(quest);
		}

		public virtual void RegisterForQuestEvents(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			if (quest.hasOfferConditions && quest.GetState() != QuestState.Active)
			{
				MessageSystem.AddListener(this, "Check Offer Conditions", quest.id);
			}
			if (forwardEventsToListeners)
			{
				questAdded(quest);
				quest.questOfferable += OnQuestBecameOfferable;
				quest.stateChanged += OnQuestStateChanged;
				for (int i = 0; i < quest.nodeList.Count; i++)
				{
					quest.nodeList[i].stateChanged += OnQuestNodeStateChanged;
				}
			}
		}

		public virtual void UnregisterForQuestEvents(Quest quest)
		{
			if (quest == null)
			{
				return;
			}
			if (quest.hasOfferConditions)
			{
				MessageSystem.RemoveListener(this, "Check Offer Conditions", quest.id);
			}
			if (forwardEventsToListeners)
			{
				questRemoved(quest);
				quest.questOfferable -= OnQuestBecameOfferable;
				quest.stateChanged -= OnQuestStateChanged;
				for (int i = 0; i < quest.nodeList.Count; i++)
				{
					quest.nodeList[i].stateChanged -= OnQuestNodeStateChanged;
				}
			}
		}

		public virtual void OnMessage(MessageArgs messageArgs)
		{
			if (!string.Equals(messageArgs.message, "Check Offer Conditions"))
			{
				return;
			}
			Quest quest = FindQuest(messageArgs.parameter);
			if (!(quest != null) || !quest.hasOfferConditions)
			{
				return;
			}
			QuestState state = quest.GetState();
			if (state == QuestState.WaitingToStart || state == QuestState.Disabled)
			{
				quest.offerConditionSet.StopChecking();
				quest.offerConditionSet.StartChecking(quest.BecomeOfferable);
				if (!quest.offerConditionSet.areConditionsMet)
				{
					quest.BecomeUnofferable();
				}
			}
		}

		public virtual void OnQuestBecameOfferable(Quest quest)
		{
			questBecameOfferable(quest);
		}

		public virtual void OnQuestStateChanged(Quest quest)
		{
			questStateChanged(quest);
		}

		public virtual void OnQuestNodeStateChanged(QuestNode questNode)
		{
			questNodeStateChanged(questNode);
		}

		public override string RecordData()
		{
			if (!includeInSavedGameData)
			{
				return string.Empty;
			}
			SaveData saveData = new SaveData();
			for (int i = 0; i < questList.Count; i++)
			{
				Quest quest = questList[i];
				if (!(quest == null))
				{
					if (quest.isProcedurallyGenerated)
					{
						saveData.proceduralQuests.Add(JsonUtility.ToJson(new QuestProxy(quest)));
						continue;
					}
					saveData.staticQuestIds.Add(StringField.GetStringValue(quest.id));
					byte[] bytes = QuestStateSerializer.Serialize(quest);
					saveData.staticQuestData.Add(new ByteData(bytes));
				}
			}
			saveData.deletedStaticQuests.AddRange(deletedStaticQuests);
			return SaveSystem.Serialize(saveData);
		}

		public override void ApplyData(string data)
		{
			if (!includeInSavedGameData || string.IsNullOrEmpty(data))
			{
				return;
			}
			try
			{
				QuestMachine.isLoadingGame = true;
				MessageSystem.allowReceiveSameFrameAdded = false;
				SaveData saveData = SaveSystem.Deserialize<SaveData>(data);
				if (saveData == null)
				{
					return;
				}
				DestroyQuestInstances();
				for (int i = 0; i < saveData.proceduralQuests.Count; i++)
				{
					if (QuestMachine.allowExceptions)
					{
						AddQuestProxy(saveData.proceduralQuests[i]);
						continue;
					}
					try
					{
						AddQuestProxy(saveData.proceduralQuests[i]);
					}
					catch (Exception ex)
					{
						if (Debug.isDebugBuild)
						{
							Debug.LogWarning("Quest Machine: Unable to restore quest from serialized quest proxy. Message: " + ex.Message + "\nData: " + saveData.proceduralQuests[i], this);
						}
					}
				}
				deletedStaticQuests.Clear();
				deletedStaticQuests.AddRange(saveData.deletedStaticQuests);
				int num = Mathf.Min(saveData.staticQuestIds.Count, saveData.staticQuestData.Count);
				for (int j = 0; j < num; j++)
				{
					string questID = saveData.staticQuestIds[j];
					ByteData byteData = saveData.staticQuestData[j];
					if (string.IsNullOrEmpty(questID) || byteData == null || byteData.bytes == null || deletedStaticQuests.Contains(questID))
					{
						continue;
					}
					Quest quest = QuestMachine.GetQuestAsset(questID);
					if (quest == null)
					{
						quest = originalQuestList.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), questID));
					}
					if (quest == null && Debug.isDebugBuild)
					{
						Debug.LogError("Quest Machine: " + name + " Can't find quest " + saveData.staticQuestIds[j] + ". Is it registered with Quest Machine?", this);
					}
					if (!(quest == null))
					{
						quest = quest.Clone();
						AddQuest(quest, delayStartup: true);
					}
				}
				for (int num2 = 0; num2 < num; num2++)
				{
					string questID2 = saveData.staticQuestIds[num2];
					ByteData byteData2 = saveData.staticQuestData[num2];
					if (string.IsNullOrEmpty(questID2) || byteData2 == null || byteData2.bytes == null || deletedStaticQuests.Contains(questID2))
					{
						continue;
					}
					Quest quest2 = FindQuest(questID2);
					if (quest2 == null)
					{
						quest2 = originalQuestList.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), questID2));
					}
					if (quest2 == null)
					{
						continue;
					}
					if (QuestMachine.allowExceptions)
					{
						QuestStateSerializer.DeserializeInto(quest2, byteData2.bytes, allowThrowExceptions: true);
						continue;
					}
					try
					{
						QuestStateSerializer.DeserializeInto(quest2, byteData2.bytes, allowThrowExceptions: true);
					}
					catch (Exception ex2)
					{
						try
						{
							if (Debug.isDebugBuild)
							{
								Debug.LogWarning("Quest Machine: Unable to restore quest: " + quest2.name + ". Message: " + ex2.Message, this);
							}
							UnityEngine.Object.Destroy(quest2);
						}
						catch (Exception)
						{
						}
						quest2 = quest2.Clone();
						AddQuest(quest2, delayStartup: true);
					}
				}
				if (addNewQuestsSinceSavedGame)
				{
					for (int num3 = 0; num3 < originalQuestList.Count; num3++)
					{
						Quest quest3 = originalQuestList[num3];
						if (!(quest3 == null))
						{
							Quest quest4 = FindQuest(quest3.id);
							if (quest4 == null)
							{
								quest4 = quest3.Clone();
								AddQuest(quest4, delayStartup: true);
							}
						}
					}
				}
				QuestMachineMessages.RefreshIndicator(this, QuestMachineMessages.GetID(this));
			}
			finally
			{
				SaveSystem.framesToWaitBeforeSaveDataAppliedEvent = 1;
				QuestMachineConfiguration.instance.StartCoroutine(SetIsLoadingGameFalseAfter2Frames());
			}
		}

		private void AddQuestProxy(string data)
		{
			QuestProxy questProxy = JsonUtility.FromJson<QuestProxy>(data);
			if (questProxy != null)
			{
				Quest quest = ScriptableObject.CreateInstance<Quest>();
				quest.name = questProxy.displayName;
				questProxy.CopyTo(quest);
				AddQuest(quest, delayStartup: true);
			}
		}

		protected IEnumerator SetIsLoadingGameFalseAfter2Frames()
		{
			yield return null;
			MessageSystem.allowReceiveSameFrameAdded = true;
			yield return null;
			QuestMachine.isLoadingGame = false;
		}

		public override void OnRestartGame()
		{
			ResetToOriginalState();
		}
	}
}
