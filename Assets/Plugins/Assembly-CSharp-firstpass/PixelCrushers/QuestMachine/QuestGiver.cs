using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestGiver : IdentifiableQuestListContainer
	{
		[Tooltip("Text table used to look up tags.")]
		[SerializeField]
		private TextTable m_textTable;

		[Tooltip("The UI content to show when the quest giver has no quests to offer.")]
		[SerializeField]
		private BasicUIContent m_noQuestsUIContents = new BasicUIContent();

		[Tooltip("The UI content to show when the quest giver has more than one quest to offer. Shown above the quest list.")]
		[SerializeField]
		private BasicUIContent m_offerableQuestsUIContents = new BasicUIContent();

		[Tooltip("The UI content to show when the quest giver has more than one active quest. Shown above the quest list.")]
		[SerializeField]
		private BasicUIContent m_activeQuestsUIContents = new BasicUIContent();

		[Tooltip("What to show in dialogue when quest giver only has completed quests.")]
		[SerializeField]
		private CompletedQuestDialogueMode m_completedQuestDialogueMode;

		[Tooltip("The quest dialogue UI to use when conversing with the player. If unassigned, uses the default dialogue UI.")]
		[SerializeField]
		[IQuestDialogueUIInspectorField]
		private Object m_questDialogueUI;

		[Tooltip("Frequency in seconds at which to check quest cooldowns in case a quest becomes offerable again and should update the indicator UI. Set to zero to bypass checking.")]
		[SerializeField]
		private float m_cooldownCheckFrequency;

		private QuestListContainer m_playerQuestListContainer;

		private QuestParticipantTextInfo m_myQuestGiverTextinfo;

		protected string overrideQuestIDToShowInDialogue = string.Empty;

		public TextTable textTable
		{
			get
			{
				return m_textTable;
			}
			set
			{
				m_textTable = value;
			}
		}

		public BasicUIContent noQuestsUIContents
		{
			get
			{
				return m_noQuestsUIContents;
			}
			set
			{
				m_noQuestsUIContents = value;
			}
		}

		public BasicUIContent offerableQuestsUIContents
		{
			get
			{
				return m_offerableQuestsUIContents;
			}
			set
			{
				m_offerableQuestsUIContents = value;
			}
		}

		public BasicUIContent activeQuestsUIContents
		{
			get
			{
				return m_activeQuestsUIContents;
			}
			set
			{
				m_activeQuestsUIContents = value;
			}
		}

		public CompletedQuestDialogueMode completedQuestDialogueMode
		{
			get
			{
				if (m_completedQuestDialogueMode == CompletedQuestDialogueMode.SameAsGlobal)
				{
					if (QuestMachine.completedQuestDialogueMode == CompletedQuestGlobalDialogueMode.ShowCompletedQuest)
					{
						return CompletedQuestDialogueMode.ShowCompletedQuest;
					}
					return CompletedQuestDialogueMode.ShowNoQuests;
				}
				return m_completedQuestDialogueMode;
			}
			set
			{
				m_completedQuestDialogueMode = value;
			}
		}

		public IQuestDialogueUI questDialogueUI
		{
			get
			{
				if (!(m_questDialogueUI is IQuestDialogueUI))
				{
					return QuestMachine.defaultQuestDialogueUI;
				}
				return m_questDialogueUI as IQuestDialogueUI;
			}
			set
			{
				m_questDialogueUI = value as Object;
			}
		}

		public float cooldownCheckFrequency
		{
			get
			{
				return m_cooldownCheckFrequency;
			}
			set
			{
				m_cooldownCheckFrequency = value;
				if (Application.isPlaying)
				{
					RestartCooldownCheckInvokeRepeating();
				}
			}
		}

		protected List<Quest> nonOfferableQuests { get; set; }

		protected List<Quest> offerableQuests { get; set; }

		protected List<Quest> activeQuests { get; set; }

		protected List<Quest> completedQuests { get; set; }

		protected GameObject player { get; set; }

		protected QuestParticipantTextInfo playerTextInfo { get; set; }

		protected bool allowBackButton { get; set; }

		protected QuestListContainer playerQuestListContainer
		{
			get
			{
				if (m_playerQuestListContainer == null && player != null)
				{
					m_playerQuestListContainer = player.GetComponent<QuestListContainer>();
				}
				return m_playerQuestListContainer;
			}
			set
			{
				m_playerQuestListContainer = value;
			}
		}

		protected QuestParticipantTextInfo myQuestGiverTextInfo
		{
			get
			{
				if (m_myQuestGiverTextinfo == null)
				{
					m_myQuestGiverTextinfo = new QuestParticipantTextInfo(id, displayName, image, textTable);
				}
				return m_myQuestGiverTextinfo;
			}
		}

		public static string GetDisplayName(QuestGiver questGiver)
		{
			if (!(questGiver != null))
			{
				return string.Empty;
			}
			return StringField.GetStringValue(questGiver.displayName);
		}

		public override void Reset()
		{
			base.Reset();
			forwardEventsToListeners = true;
		}

		public override void Awake()
		{
			base.Awake();
			nonOfferableQuests = new List<Quest>();
			offerableQuests = new List<Quest>();
			activeQuests = new List<Quest>();
			completedQuests = new List<Quest>();
			allowBackButton = false;
		}

		public override void OnEnable()
		{
			base.OnEnable();
			if (cooldownCheckFrequency > 0f)
			{
				InvokeRepeating("UpdateCooldowns", cooldownCheckFrequency, cooldownCheckFrequency);
			}
		}

		public override void OnDisable()
		{
			CancelInvoke("UpdateCooldowns");
			base.OnDisable();
		}

		protected void RestartCooldownCheckInvokeRepeating()
		{
			CancelInvoke("UpdateCooldowns");
			if (cooldownCheckFrequency > 0f)
			{
				InvokeRepeating("UpdateCooldowns", cooldownCheckFrequency, cooldownCheckFrequency);
			}
		}

		private void UpdateCooldowns()
		{
			for (int i = 0; i < questList.Count; i++)
			{
				Quest quest = questList[i];
				if (quest != null && quest.GetState() == QuestState.WaitingToStart)
				{
					quest.UpdateCooldown();
				}
			}
		}

		public override void Start()
		{
			base.Start();
			BackfillInfoFromEntityType();
			DeleteUnavailableQuests();
			AssignGiverIDToQuests();
			QuestMachineMessages.RefreshIndicators(this);
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			DestroyBasicUIContent();
		}

		private void DestroyBasicUIContent()
		{
			if (noQuestsUIContents != null)
			{
				noQuestsUIContents.DestroyContentList();
			}
			if (offerableQuestsUIContents != null)
			{
				offerableQuestsUIContents.DestroyContentList();
			}
			if (activeQuestsUIContents != null)
			{
				activeQuestsUIContents.DestroyContentList();
			}
		}

		public override void ResetToOriginalState()
		{
			base.ResetToOriginalState();
			BackfillInfoFromEntityType();
			DeleteUnavailableQuests();
			AssignGiverIDToQuests();
		}

		protected void BackfillInfoFromEntityType()
		{
			if (!(questEntity == null))
			{
				if (StringField.IsNullOrEmpty(id))
				{
					id = questEntity.id;
				}
				if (StringField.IsNullOrEmpty(displayName))
				{
					displayName = questEntity.displayName;
				}
				if (image == null)
				{
					image = questEntity.image;
				}
			}
		}

		public override void DeleteQuest(StringField questID)
		{
			FindQuest(questID).ClearQuestIndicatorStates();
			base.DeleteQuest(questID);
		}

		protected void DeleteUnavailableQuests()
		{
			if (questList == null || questList.Count == 0)
			{
				return;
			}
			for (int num = questList.Count - 1; num >= 0; num--)
			{
				Quest quest = questList[num];
				if (quest != null && quest.timesAccepted >= quest.maxTimes)
				{
					DeleteQuest(quest);
				}
			}
		}

		protected void AssignGiverIDToQuests()
		{
			for (int i = 0; i < questList.Count; i++)
			{
				Quest quest = questList[i];
				if (!(quest == null))
				{
					quest.AssignQuestGiver(myQuestGiverTextInfo);
				}
			}
		}

		public override Quest AddQuest(Quest quest)
		{
			if (quest == null)
			{
				return null;
			}
			Quest quest2 = base.AddQuest(quest);
			if (quest2 == null)
			{
				return null;
			}
			quest2.AssignQuestGiver(myQuestGiverTextInfo);
			QuestMachineMessages.RefreshUIs(this);
			return quest2;
		}

		public virtual bool HasOfferableOrActiveQuest()
		{
			return HasOfferableOrActiveQuest(null);
		}

		public virtual List<Quest> GetOfferableQuests()
		{
			return GetOfferableQuests(null);
		}

		public virtual List<Quest> GetActiveQuests()
		{
			return GetActiveQuests(null);
		}

		public virtual bool HasOfferableOrActiveQuest(GameObject player)
		{
			RecordQuestsByState(player);
			if (offerableQuests.Count <= 0)
			{
				return activeQuests.Count > 0;
			}
			return true;
		}

		public virtual List<Quest> GetOfferableQuests(GameObject player)
		{
			RecordQuestsByState(player);
			return offerableQuests;
		}

		public virtual List<Quest> GetActiveQuests(GameObject player)
		{
			RecordQuestsByState(player);
			return activeQuests;
		}

		protected virtual void RecordQuestsByState(GameObject player)
		{
			if (player == null)
			{
				player = FindPlayerGameObject();
			}
			this.player = player;
			RecordQuestsByState();
		}

		public virtual void RecordQuestsByState()
		{
			RecordRelevantPlayerQuests();
			RecordOfferableQuests();
			RemoveQuestsWithNoDialogue(QuestState.WaitingToStart);
			RemoveQuestsWithNoDialogue(QuestState.Active);
		}

		protected virtual void RecordRelevantPlayerQuests()
		{
			activeQuests.Clear();
			completedQuests.Clear();
			if (playerQuestListContainer == null || playerQuestListContainer.questList == null)
			{
				return;
			}
			for (int i = 0; i < playerQuestListContainer.questList.Count; i++)
			{
				Quest quest = playerQuestListContainer.questList[i];
				if (quest == null)
				{
					continue;
				}
				QuestState state = quest.GetState();
				if (object.Equals(quest.questGiverID, id))
				{
					switch (state)
					{
					case QuestState.Active:
						activeQuests.Add(quest);
						break;
					case QuestState.Successful:
					case QuestState.Failed:
						completedQuests.Add(quest);
						break;
					}
				}
				else if (state == QuestState.Active && quest.speakers.Contains(StringField.GetStringValue(id)))
				{
					activeQuests.Add(quest);
				}
			}
		}

		protected virtual void RemoveQuestsWithNoDialogue(QuestState questState)
		{
			List<Quest> list = questState switch
			{
				QuestState.Active => activeQuests, 
				QuestState.WaitingToStart => offerableQuests, 
				_ => completedQuests, 
			};
			if (list == null || list.Count == 0)
			{
				return;
			}
			QuestParticipantTextInfo speaker = new QuestParticipantTextInfo(id, displayName, image, textTable);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				Quest quest = list[num];
				if (!(quest.questGiverID == null) && !object.Equals(quest.questGiverID, id) && !((questState == QuestState.WaitingToStart) ? (quest.offerContentList.Count > 0) : quest.HasContent(QuestContentCategory.Dialogue, speaker)))
				{
					list.RemoveAt(num);
				}
			}
		}

		protected virtual void RemoveCompletedQuestsWithNoDialogue()
		{
			RemoveQuestsWithNoDialogue(QuestState.Successful);
		}

		protected virtual void RecordOfferableQuests()
		{
			nonOfferableQuests.Clear();
			offerableQuests.Clear();
			if (questList == null || playerQuestListContainer == null || playerQuestListContainer.questList == null)
			{
				return;
			}
			for (int i = 0; i < questList.Count; i++)
			{
				Quest quest = questList[i];
				if (quest == null || quest.GetState() != QuestState.WaitingToStart)
				{
					continue;
				}
				Quest quest2 = playerQuestListContainer.FindQuest(quest.id);
				bool flag = quest2 != null && quest2.GetState() == QuestState.Active;
				if (IsDoingSimilarGeneratedQuest(quest, playerQuestListContainer))
				{
					flag = true;
				}
				quest.UpdateCooldown();
				if (quest.canOffer && quest.RecheckOfferConditions() && !flag && (quest2 == null || quest2.timesAccepted < quest.maxTimes))
				{
					if (!quest.noRepeatIfSuccessful || !PlayerHasSuccessfullyCompleted(quest.id))
					{
						offerableQuests.Add(quest);
					}
				}
				else if (quest2 == null)
				{
					nonOfferableQuests.Add(quest);
				}
			}
		}

		protected virtual bool PlayerHasSuccessfullyCompleted(StringField questID)
		{
			if (StringField.IsNullOrEmpty(questID) || playerQuestListContainer == null)
			{
				return false;
			}
			Quest quest = playerQuestListContainer.FindQuest(questID);
			if (!(quest == null))
			{
				return quest.GetState() == QuestState.Successful;
			}
			return false;
		}

		protected virtual bool IsDoingSimilarGeneratedQuest(Quest quest, QuestListContainer playerQuestListContainer)
		{
			if (quest == null || playerQuestListContainer == null || !quest.isProcedurallyGenerated || activeQuests == null)
			{
				return false;
			}
			for (int i = 0; i < activeQuests.Count; i++)
			{
				Quest quest2 = activeQuests[i];
				if (!(quest2 == null) && quest2.tagDictionary.ContainsTag("{ACTION}") && quest.tagDictionary.ContainsTag("{ACTION}") && string.Equals(quest2.tagDictionary.dict["{ACTION}"], quest.tagDictionary.dict["{ACTION}"]) && quest2.tagDictionary.ContainsTag("{TARGET}") && quest.tagDictionary.ContainsTag("{TARGET}") && string.Equals(quest2.tagDictionary.dict["{TARGET}"], quest.tagDictionary.dict["{TARGET}"]))
				{
					return true;
				}
			}
			return false;
		}

		public virtual GameObject FindPlayerJournalGameObject()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].GetComponent<QuestListContainer>() != null)
				{
					return array[i];
				}
			}
			QuestJournal questJournal = GameObjectUtility.FindFirstObjectByType<QuestJournal>();
			if (!(questJournal != null))
			{
				return null;
			}
			return questJournal.gameObject;
		}

		public virtual GameObject FindPlayerGameObject()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].GetComponent<QuestListContainer>() != null)
				{
					return array[i];
				}
			}
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				return gameObject;
			}
			QuestJournal questJournal = GameObjectUtility.FindFirstObjectByType<QuestJournal>();
			if (!(questJournal != null))
			{
				return null;
			}
			return questJournal.gameObject;
		}

		public virtual void StartDialogueWithPlayer()
		{
			StartDialogue(null);
		}

		public virtual void StartDialogue(GameObject player)
		{
			if (questDialogueUI == null && Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: Can't start dialogue with " + name + ". Quest Giver doesn't have access to a quest dialogue UI.", this);
				return;
			}
			QuestMachineTags.fallbackTextTable = textTable;
			this.player = player;
			SetupPlayerDialogueInfo();
			player = this.player;
			playerTextInfo = new QuestParticipantTextInfo(QuestMachineMessages.GetID(player), QuestMachineMessages.GetDisplayName(player), null, null);
			QuestMachineMessages.Greet(player, this, id);
			RecordQuestsByState();
			StartMostRelevantDialogue();
			QuestMachineMessages.Greeted(player, this, id);
		}

		public virtual void SetupPlayerDialogueInfo()
		{
			if (player == null)
			{
				player = FindPlayerGameObject();
			}
			if (player == null && Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: Can't start dialogue with " + name + ". No quester specified.", this);
				return;
			}
			playerQuestListContainer = player.GetComponent<QuestListContainer>();
			if (playerQuestListContainer == null)
			{
				QuestMachineID component = player.GetComponent<QuestMachineID>();
				if (component != null && component.questListContainer != null)
				{
					playerQuestListContainer = component.questListContainer;
				}
				else
				{
					GameObject gameObject = FindPlayerJournalGameObject();
					playerQuestListContainer = ((gameObject != null) ? gameObject.GetComponent<QuestListContainer>() : null);
				}
			}
			if (playerQuestListContainer == null && Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: Can't start dialogue with " + name + ". Quester " + player.name + " doesn't have a Quest Journal and can't find one in scene.", this);
			}
		}

		public virtual void StartSpecifiedQuestDialogueWithPlayer(string questID)
		{
			overrideQuestIDToShowInDialogue = questID;
			StartDialogueWithPlayer();
		}

		public virtual void StartSpecifiedQuestDialogue(GameObject player, string questID)
		{
			overrideQuestIDToShowInDialogue = questID;
			StartDialogue(player);
		}

		protected virtual void StartMostRelevantDialogue()
		{
			if (!string.IsNullOrEmpty(overrideQuestIDToShowInDialogue))
			{
				Quest quest = activeQuests.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), overrideQuestIDToShowInDialogue)) ?? offerableQuests.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), overrideQuestIDToShowInDialogue)) ?? nonOfferableQuests.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), overrideQuestIDToShowInDialogue)) ?? completedQuests.Find((Quest x) => string.Equals(StringField.GetStringValue(x.id), overrideQuestIDToShowInDialogue));
				if (quest != null)
				{
					if (activeQuests.Contains(quest))
					{
						ShowActiveQuest(quest);
					}
					else if (offerableQuests.Contains(quest))
					{
						ShowOfferQuest(quest);
					}
					else if (nonOfferableQuests.Contains(quest))
					{
						ShowOfferConditionsUnmet(quest);
					}
					else
					{
						ShowCompletedQuest(quest);
					}
					return;
				}
			}
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: " + name + ".StartDialogue: #offerable=" + offerableQuests.Count + " #active=" + activeQuests.Count + " #completed=" + completedQuests.Count, this);
			}
			if (activeQuests.Count + offerableQuests.Count >= 2)
			{
				ShowQuestList();
				return;
			}
			if (activeQuests.Count == 1)
			{
				ShowActiveQuest(activeQuests[0]);
				return;
			}
			if (offerableQuests.Count == 1)
			{
				ShowOfferQuest(offerableQuests[0]);
				return;
			}
			if (nonOfferableQuests.Count >= 1)
			{
				ShowOfferConditionsUnmet();
				return;
			}
			RemoveCompletedQuestsWithNoDialogue();
			if (completedQuests.Count > 0 && completedQuestDialogueMode == CompletedQuestDialogueMode.ShowCompletedQuest)
			{
				ShowCompletedQuest();
			}
			else
			{
				ShowNoQuestsToDiscuss();
			}
		}

		public virtual void StopDialogue()
		{
			if (questDialogueUI != null)
			{
				questDialogueUI.Hide();
			}
		}

		protected virtual void ShowNoQuestsToDiscuss()
		{
			questDialogueUI.ShowContents(myQuestGiverTextInfo, noQuestsUIContents.contentList);
		}

		public virtual void ShowQuestList()
		{
			questDialogueUI.ShowQuestList(myQuestGiverTextInfo, activeQuestsUIContents.contentList, activeQuests, offerableQuestsUIContents.contentList, offerableQuests, OnSelectQuest);
		}

		protected virtual void ShowOfferConditionsUnmet()
		{
			questDialogueUI.ShowOfferConditionsUnmet(myQuestGiverTextInfo, noQuestsUIContents.contentList, nonOfferableQuests);
		}

		protected virtual void ShowOfferConditionsUnmet(Quest quest)
		{
			questDialogueUI.ShowOfferConditionsUnmet(myQuestGiverTextInfo, noQuestsUIContents.contentList, new List<Quest> { quest });
		}

		protected virtual void ShowOfferQuest(Quest quest)
		{
			if (questDialogueUI == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: There is no Quest Dialogue UI.", this);
				}
				return;
			}
			if (quest == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: The quest passed to ShowOfferQuest() is null.", this);
				}
				return;
			}
			if (playerQuestListContainer == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: There is no Player Quest List Container. Can't offer quest '" + quest.title?.ToString() + "'.", this);
				}
				return;
			}
			quest.greeterID = StringField.GetStringValue(playerTextInfo.id);
			quest.greeter = StringField.GetStringValue(playerTextInfo.displayName);
			QuestMachineMessages.DiscussQuest(player, this, id, quest.id);
			playerQuestListContainer.DeleteQuest(quest.id);
			questDialogueUI.ShowOfferQuest(myQuestGiverTextInfo, quest, OnAcceptQuest, OnQuestBackButton);
			QuestMachineMessages.DiscussedQuest(player, this, id, quest.id);
		}

		protected virtual void ShowActiveQuest(Quest quest)
		{
			QuestParameterDelegate questParameterDelegate = null;
			if (activeQuests.Count + offerableQuests.Count >= 2)
			{
				questParameterDelegate = OnQuestBackButton;
				allowBackButton = true;
			}
			quest.greeterID = StringField.GetStringValue(playerTextInfo.id);
			quest.greeter = StringField.GetStringValue(playerTextInfo.displayName);
			QuestMachineMessages.DiscussQuest(player, this, id, quest.id);
			questDialogueUI.ShowActiveQuest(myQuestGiverTextInfo, quest, OnContinueActiveQuest, questParameterDelegate);
			QuestMachineMessages.DiscussedQuest(player, this, id, quest.id);
			if (questParameterDelegate == null)
			{
				RecordQuestsByState();
				int num = activeQuests.Count;
				if (quest != null && quest.GetState() == QuestState.Active)
				{
					num--;
				}
				if (num + offerableQuests.Count > 0 && questDialogueUI is UnityUIQuestDialogueUI)
				{
					allowBackButton = true;
					(questDialogueUI as UnityUIQuestDialogueUI).SetBackHandler(OnQuestBackButton);
				}
			}
		}

		protected virtual void ShowCompletedQuest()
		{
			if (completedQuests != null)
			{
				foreach (Quest completedQuest in completedQuests)
				{
					if (!(completedQuest == null) && completedQuest.GetContentList(QuestContentCategory.Dialogue).Count != 0)
					{
						questDialogueUI.ShowCompletedQuest(myQuestGiverTextInfo, completedQuests);
						return;
					}
				}
			}
			ShowNoQuestsToDiscuss();
		}

		protected virtual void ShowCompletedQuest(Quest quest)
		{
			questDialogueUI.ShowCompletedQuest(myQuestGiverTextInfo, new List<Quest> { quest });
		}

		protected virtual void OnSelectQuest(Quest quest)
		{
			switch (quest.GetState())
			{
			case QuestState.WaitingToStart:
				ShowOfferQuest(quest);
				break;
			case QuestState.Active:
				ShowActiveQuest(quest);
				break;
			}
		}

		protected virtual void OnAcceptQuest(Quest quest)
		{
			GiveQuestToQuester(quest, playerTextInfo, playerQuestListContainer);
			RecordQuestsByState();
			if (offerableQuests.Count >= 1 && activeQuests.Count + offerableQuests.Count >= 2)
			{
				questDialogueUI.ShowQuestList(myQuestGiverTextInfo, activeQuestsUIContents.contentList, activeQuests, offerableQuestsUIContents.contentList, offerableQuests, OnSelectQuest);
			}
			else
			{
				questDialogueUI.Hide();
			}
		}

		protected virtual void OnQuestBackButton(Quest quest)
		{
			if (activeQuests.Contains(quest) && quest.GetState() != QuestState.Active)
			{
				activeQuests.Remove(quest);
			}
			RecordQuestsByState();
			if (activeQuests.Count + offerableQuests.Count >= 2 || allowBackButton)
			{
				questDialogueUI.ShowQuestList(myQuestGiverTextInfo, activeQuestsUIContents.contentList, activeQuests, offerableQuestsUIContents.contentList, offerableQuests, OnSelectQuest);
				allowBackButton = false;
			}
			else
			{
				questDialogueUI.Hide();
			}
		}

		protected virtual void OnContinueActiveQuest(Quest quest)
		{
			questDialogueUI.Hide();
		}

		public virtual void GiveQuestToQuester(Quest quest, QuestParticipantTextInfo questerTextInfo, QuestListContainer questerQuestListContainer)
		{
			if (quest == null)
			{
				Debug.LogWarning("Quest Machine: " + name + ".GiveQuestToQuester - quest is null.", this);
				return;
			}
			if (questerTextInfo == null)
			{
				Debug.LogWarning("Quest Machine: " + name + ".GiveQuestToQuester - questerTextInfo is null.", this);
				return;
			}
			if (questerQuestListContainer == null)
			{
				Debug.LogWarning("Quest Machine: " + name + ".GiveQuestToQuester - questerQuestListContainer is null.", this);
				return;
			}
			Quest quest2 = quest.Clone();
			quest.timesAccepted++;
			if (quest.timesAccepted >= quest.maxTimes)
			{
				DeleteQuest(quest.id);
			}
			else
			{
				quest.StartCooldown();
			}
			quest2.AssignQuestGiver(myQuestGiverTextInfo);
			quest2.AssignQuester(questerTextInfo);
			quest2.timesAccepted = 1;
			if (questerQuestListContainer.questList.Count > 0)
			{
				for (int num = questerQuestListContainer.questList.Count - 1; num >= 0; num--)
				{
					Quest quest3 = questerQuestListContainer.questList[num];
					if (!(quest3 == null) && object.Equals(quest3.id, quest.id) && quest3.GetState() != QuestState.Active)
					{
						quest2.timesAccepted++;
						questerQuestListContainer.DeleteQuest(quest3);
					}
				}
			}
			questerQuestListContainer.deletedStaticQuests.Remove(StringField.GetStringValue(quest2.id));
			questerQuestListContainer.AddQuest(quest2);
			quest2.SetState(QuestState.Active);
			QuestMachineMessages.RefreshIndicators(quest2);
		}

		public virtual void GiveQuestToQuester(Quest quest, QuestListContainer questerQuestListContainer)
		{
			if (!(quest == null))
			{
				if (questerQuestListContainer == null)
				{
					Debug.LogWarning("Quest Machine: " + name + ".GiveQuestToQuester - quester (QuestListContainer) is null.", this);
					return;
				}
				QuestParticipantTextInfo questerTextInfo = new QuestParticipantTextInfo(QuestMachineMessages.GetID(questerQuestListContainer.gameObject), QuestMachineMessages.GetDisplayName(questerQuestListContainer.gameObject), null, null);
				GiveQuestToQuester(quest, questerTextInfo, questerQuestListContainer);
			}
		}

		public virtual void GiveQuestToQuester(Quest quest, string questerID)
		{
			GiveQuestToQuester(quest, QuestMachine.GetQuestListContainer(questerID));
		}

		public virtual void GiveQuestToQuester(Quest quest, StringField questerID)
		{
			GiveQuestToQuester(quest, StringField.GetStringValue(questerID));
		}

		public virtual void GiveAllQuestsToQuester(QuestListContainer questerQuestListContainer)
		{
			if (questerQuestListContainer == null || questList.Count == 0)
			{
				return;
			}
			for (int num = questList.Count - 1; num >= 0; num--)
			{
				Quest quest = questList[num];
				if (quest != null && !questerQuestListContainer.ContainsQuest(quest.id))
				{
					GiveQuestToQuester(questList[num], questerQuestListContainer);
				}
			}
		}

		public virtual void GiveAllQuestsToQuester(string questerID)
		{
			GiveAllQuestsToQuester(QuestMachine.GetQuestListContainer(questerID));
		}

		public virtual void GiveAllQuestsToQuester(StringField questerID)
		{
			GiveAllQuestsToQuester(StringField.GetStringValue(questerID));
		}

		public virtual void GiveAllQuestsToQuester(GameObject quester)
		{
			if (!(quester == null))
			{
				GiveAllQuestsToQuester(quester.GetComponent<QuestListContainer>());
			}
		}
	}
}
