using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIQuestJournalUI : UnityUIBaseUI, IQuestJournalUI
	{
		public enum SendMessageOnOpen
		{
			Never = 0,
			Always = 1,
			NotWhenUsingMouse = 2
		}

		[Header("Selection Panel")]
		[SerializeField]
		private RectTransform m_questSelectionContentContainer;

		[SerializeField]
		private UnityUIFoldoutTemplate m_questGroupTemplate;

		[SerializeField]
		private UnityUIQuestNameButtonTemplate m_activeQuestNameTemplate;

		[SerializeField]
		private UnityUIQuestNameButtonTemplate m_completedQuestNameTemplate;

		[Tooltip("Show all groups expanded.")]
		[SerializeField]
		private bool m_alwaysExpandAllGroups;

		[Tooltip("Show details when pointer hovers quest name.")]
		[SerializeField]
		private bool m_showDetailsOnFocus;

		[Tooltip("Include completed quests in selection panel.")]
		[SerializeField]
		private bool m_showCompletedQuests = true;

		[Header("Details Panel")]
		[SerializeField]
		private RectTransform m_questDetailsContentContainer;

		[SerializeField]
		private UnityUITextTemplate m_questHeadingTextTemplate;

		[SerializeField]
		private UnityUITextTemplate[] m_subheadingTemplates;

		[SerializeField]
		private UnityUITextTemplate m_questBodyTextTemplate;

		[SerializeField]
		private UnityUIIconListTemplate m_iconListTemplate;

		[SerializeField]
		private UnityUIButtonListTemplate m_buttonListTemplate;

		[SerializeField]
		private RectTransform m_questDetailsButtonContainer;

		[SerializeField]
		private UnityUIButtonTemplate m_trackButtonTemplate;

		[SerializeField]
		private UnityUIButtonTemplate m_abandonButtonTemplate;

		[Header("Abandon Quest Panel")]
		[SerializeField]
		private UIPanel m_abandonQuestPanel;

		[SerializeField]
		private UITextField m_abandonQuestNameText;

		[Header("Misc")]
		[SerializeField]
		private bool m_sortAlphabetically = true;

		[SerializeField]
		private bool m_showDisplayNameInHeading;

		[SerializeField]
		private bool m_showDialogueContentIfNoJournalContent;

		[SerializeField]
		private bool m_showOfferContentIfNoJournalOrDialogueContent;

		[SerializeField]
		private bool m_showQuestsThatHaveNoContent = true;

		[SerializeField]
		private bool m_showFirstQuestDetailsOnOpen;

		[Tooltip("Show Track toggle button in quest details panel.")]
		[SerializeField]
		private bool m_showTrackButtonInDetails;

		[SerializeField]
		private SendMessageOnOpen m_sendMessageOnOpen = SendMessageOnOpen.NotWhenUsingMouse;

		[SerializeField]
		private string m_openMessage = "Pause Player";

		[SerializeField]
		private string m_closeMessage = "Unpause Player";

		protected List<string> collapsedGroupNames = new List<string>();

		private Coroutine m_refreshCoroutine;

		private bool m_mustSendCloseMessage;

		private bool m_hasInitialized;

		private bool m_justShown;

		private bool m_justToggledTracking;

		public RectTransform questSelectionContentContainer
		{
			get
			{
				return m_questSelectionContentContainer;
			}
			set
			{
				m_questSelectionContentContainer = value;
			}
		}

		public UnityUIFoldoutTemplate questGroupTemplate
		{
			get
			{
				return m_questGroupTemplate;
			}
			set
			{
				m_questGroupTemplate = value;
			}
		}

		public UnityUIQuestNameButtonTemplate activeQuestNameTemplate
		{
			get
			{
				return m_activeQuestNameTemplate;
			}
			set
			{
				m_activeQuestNameTemplate = value;
			}
		}

		public UnityUIQuestNameButtonTemplate completedQuestNameTemplate
		{
			get
			{
				return m_completedQuestNameTemplate;
			}
			set
			{
				m_completedQuestNameTemplate = value;
			}
		}

		public bool alwaysExpandAllGroups
		{
			get
			{
				return m_alwaysExpandAllGroups;
			}
			set
			{
				m_alwaysExpandAllGroups = value;
			}
		}

		public bool showDetailsOnFocus
		{
			get
			{
				return m_showDetailsOnFocus;
			}
			set
			{
				m_showDetailsOnFocus = value;
			}
		}

		public bool showTrackButtonInDetails
		{
			get
			{
				return m_showTrackButtonInDetails;
			}
			set
			{
				m_showTrackButtonInDetails = value;
			}
		}

		public bool showCompletedQuests
		{
			get
			{
				return m_showCompletedQuests;
			}
			set
			{
				m_showCompletedQuests = value;
			}
		}

		public RectTransform questDetailsContentContainer
		{
			get
			{
				return m_questDetailsContentContainer;
			}
			set
			{
				m_questDetailsContentContainer = value;
			}
		}

		public UnityUITextTemplate questHeadingTextTemplate
		{
			get
			{
				return m_questHeadingTextTemplate;
			}
			set
			{
				m_questHeadingTextTemplate = value;
			}
		}

		public UnityUITextTemplate[] subheadingTemplates
		{
			get
			{
				return m_subheadingTemplates;
			}
			set
			{
				m_subheadingTemplates = value;
			}
		}

		public UnityUITextTemplate questBodyTextTemplate
		{
			get
			{
				return m_questBodyTextTemplate;
			}
			set
			{
				m_questBodyTextTemplate = value;
			}
		}

		public UnityUIIconListTemplate iconListTemplate
		{
			get
			{
				return m_iconListTemplate;
			}
			set
			{
				m_iconListTemplate = value;
			}
		}

		public UnityUIButtonListTemplate buttonListTemplate
		{
			get
			{
				return m_buttonListTemplate;
			}
			set
			{
				m_buttonListTemplate = value;
			}
		}

		public UnityUIButtonTemplate trackButtonTemplate
		{
			get
			{
				return m_trackButtonTemplate;
			}
			set
			{
				m_trackButtonTemplate = value;
			}
		}

		public UnityUIButtonTemplate abandonButtonTemplate
		{
			get
			{
				return m_abandonButtonTemplate;
			}
			set
			{
				m_abandonButtonTemplate = value;
			}
		}

		public UIPanel abandonQuestPanel
		{
			get
			{
				return m_abandonQuestPanel;
			}
			set
			{
				m_abandonQuestPanel = value;
			}
		}

		public UITextField abandonQuestNameText
		{
			get
			{
				return m_abandonQuestNameText;
			}
			set
			{
				m_abandonQuestNameText = value;
			}
		}

		public bool showDisplayNameInHeading
		{
			get
			{
				return m_showDisplayNameInHeading;
			}
			set
			{
				m_showDisplayNameInHeading = value;
			}
		}

		public bool showDialogueContentIfNoJournalContent
		{
			get
			{
				return m_showDialogueContentIfNoJournalContent;
			}
			set
			{
				m_showDialogueContentIfNoJournalContent = value;
			}
		}

		public bool showOfferContentIfNoJournalOrDialogueContent
		{
			get
			{
				return m_showOfferContentIfNoJournalOrDialogueContent;
			}
			set
			{
				m_showOfferContentIfNoJournalOrDialogueContent = value;
			}
		}

		public bool showQuestsThatHaveNoContent
		{
			get
			{
				return m_showQuestsThatHaveNoContent;
			}
			set
			{
				m_showQuestsThatHaveNoContent = value;
			}
		}

		public bool showFirstQuestDetailsOnOpen
		{
			get
			{
				return m_showFirstQuestDetailsOnOpen;
			}
			set
			{
				m_showFirstQuestDetailsOnOpen = value;
			}
		}

		protected UnityUIInstancedContentManager selectionPanelContentManager { get; set; }

		protected UnityUIInstancedContentManager detailsPanelContentManager { get; set; }

		protected bool isDrawingSelectionPanel { get; set; }

		protected override RectTransform currentContentContainer
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return questDetailsContentContainer;
				}
				return questSelectionContentContainer;
			}
		}

		protected override UnityUIInstancedContentManager currentContentManager
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return detailsPanelContentManager;
				}
				return selectionPanelContentManager;
			}
		}

		protected override UnityUITextTemplate currentHeadingTemplate
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return questHeadingTextTemplate;
				}
				return null;
			}
		}

		protected override UnityUITextTemplate[] currentSubheadingTemplates => subheadingTemplates;

		protected override UnityUITextTemplate currentBodyTemplate
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return questBodyTextTemplate;
				}
				return null;
			}
		}

		protected override UnityUIIconListTemplate currentIconListTemplate
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return iconListTemplate;
				}
				return null;
			}
		}

		protected override UnityUIButtonListTemplate currentButtonListTemplate
		{
			get
			{
				if (!isDrawingSelectionPanel)
				{
					return buttonListTemplate;
				}
				return null;
			}
		}

		protected Quest selectedQuest { get; set; }

		protected QuestJournal questJournal { get; set; }

		protected override void Awake()
		{
			base.Awake();
			selectionPanelContentManager = new UnityUIInstancedContentManager();
			detailsPanelContentManager = new UnityUIInstancedContentManager();
			m_hasInitialized = true;
		}

		protected virtual void OnDisable()
		{
			m_refreshCoroutine = null;
		}

		protected override void InitializeTemplates()
		{
			if (Debug.isDebugBuild)
			{
				if (mainPanel == null)
				{
					Debug.LogError("Quest Machine: Main Panel is unassigned.", this);
				}
				if (questSelectionContentContainer == null)
				{
					Debug.LogError("Quest Machine: Quest Selection Content Container is unassigned.", this);
				}
				if (questGroupTemplate == null)
				{
					Debug.LogError("Quest Machine: Quest Group Template is unassigned.", this);
				}
				if (activeQuestNameTemplate == null)
				{
					Debug.LogError("Quest Machine: Active Quest Name Template is unassigned.", this);
				}
				if (completedQuestNameTemplate == null && showCompletedQuests)
				{
					Debug.LogError("Quest Machine: Completed Quest Name Template is unassigned.", this);
				}
				if (questDetailsContentContainer == null)
				{
					Debug.LogError("Quest Machine: Quest Details Content Container is unassigned.", this);
				}
				if (questHeadingTextTemplate == null)
				{
					Debug.LogError("Quest Machine: Quest Heading Text Template is unassigned.", this);
				}
				if (questBodyTextTemplate == null)
				{
					Debug.LogError("Quest Machine: Quest Body Text Template is unassigned.", this);
				}
				if (iconListTemplate == null)
				{
					Debug.LogError("Quest Machine: Icon List Template is unassigned.", this);
				}
				if (iconListTemplate != null && iconListTemplate.iconTemplate == null)
				{
					Debug.LogError("Quest Machine: Icon List Template's Icon Template is unassigned.", this);
				}
				if (buttonListTemplate == null)
				{
					Debug.LogError("Quest Machine: Button List Template is unassigned.", this);
				}
				if (buttonListTemplate != null && buttonListTemplate.buttonTemplate == null)
				{
					Debug.LogError("Quest Machine: Button List Template's Button Template is unassigned.", this);
				}
				if (abandonQuestPanel == null)
				{
					Debug.LogError("Quest Machine: Abandon Quest Panel is unassigned.", this);
				}
				if (abandonQuestNameText == null)
				{
					Debug.LogError("Quest Machine: Abandon Quest Name Text is unassigned.", this);
				}
			}
			if (questGroupTemplate != null)
			{
				questGroupTemplate.gameObject.SetActive(value: false);
			}
			if (activeQuestNameTemplate != null)
			{
				activeQuestNameTemplate.gameObject.SetActive(value: false);
			}
			if (completedQuestNameTemplate != null)
			{
				completedQuestNameTemplate.gameObject.SetActive(value: false);
			}
			if (questHeadingTextTemplate != null)
			{
				questHeadingTextTemplate.gameObject.SetActive(value: false);
			}
			if (questBodyTextTemplate != null)
			{
				questBodyTextTemplate.gameObject.SetActive(value: false);
			}
			if (iconListTemplate != null)
			{
				iconListTemplate.gameObject.SetActive(value: false);
			}
			if (buttonListTemplate != null)
			{
				buttonListTemplate.gameObject.SetActive(value: false);
			}
			if (abandonButtonTemplate != null)
			{
				abandonButtonTemplate.gameObject.SetActive(value: false);
			}
			if (trackButtonTemplate != null)
			{
				trackButtonTemplate.gameObject.SetActive(value: false);
			}
		}

		public virtual void Toggle(QuestJournal questJournal)
		{
			if (isVisible)
			{
				Hide();
			}
			else
			{
				Show(questJournal);
			}
		}

		public virtual bool IsGroupExpanded(string groupName)
		{
			if (!alwaysExpandAllGroups)
			{
				return !collapsedGroupNames.Contains(groupName);
			}
			return true;
		}

		public virtual void ToggleGroup(string groupName)
		{
			if (IsGroupExpanded(groupName))
			{
				collapsedGroupNames.Add(groupName);
			}
			else
			{
				collapsedGroupNames.Remove(groupName);
			}
		}

		public virtual void Show(QuestJournal questJournal)
		{
			this.questJournal = questJournal;
			Show();
			Repaint();
			m_mustSendCloseMessage = ShouldSendOpenCloseMessage();
			m_justShown = true;
			if (ShouldSendOpenCloseMessage())
			{
				MessageSystem.SendMessage(this, m_openMessage, string.Empty);
			}
			if (showFirstQuestDetailsOnOpen)
			{
				selectedQuest = GetFirstQuest();
			}
		}

		public virtual void Show(QuestJournal questJournal, Quest quest)
		{
			Show(questJournal);
			SelectQuest(quest);
		}

		public virtual void Show(QuestJournal questJournal, StringField questID)
		{
			Show(questJournal);
			if (questJournal != null)
			{
				SelectQuest(questJournal.FindQuest(questID));
			}
		}

		public virtual void Show(QuestJournal questJournal, string questID)
		{
			Show(questJournal);
			if (questJournal != null)
			{
				SelectQuest(questJournal.FindQuest(questID));
			}
		}

		public override void Hide()
		{
			base.Hide();
			if (m_mustSendCloseMessage)
			{
				MessageSystem.SendMessage(this, m_closeMessage, string.Empty);
			}
			m_mustSendCloseMessage = false;
		}

		private bool ShouldSendOpenCloseMessage()
		{
			return m_sendMessageOnOpen switch
			{
				SendMessageOnOpen.Always => true, 
				SendMessageOnOpen.Never => false, 
				SendMessageOnOpen.NotWhenUsingMouse => InputDeviceManager.currentInputDevice != InputDevice.Mouse, 
				_ => false, 
			};
		}

		protected virtual Quest GetFirstQuest()
		{
			if (!showCompletedQuests && questJournal.questList != null)
			{
				for (int i = 0; i < questJournal.questList.Count; i++)
				{
					Quest quest = questJournal.questList[i];
					if (quest != null && !IsCompletedQuestState(quest.GetState()))
					{
						return quest;
					}
				}
				return null;
			}
			if (!(questJournal != null) || questJournal.questList == null || questJournal.questList.Count <= 0)
			{
				return null;
			}
			return questJournal.questList[0];
		}

		public virtual void Repaint(QuestJournal questJournal)
		{
			this.questJournal = questJournal;
			Repaint();
		}

		public virtual void Repaint()
		{
			if (isVisible && enabled && gameObject.activeInHierarchy && m_refreshCoroutine == null)
			{
				m_refreshCoroutine = StartCoroutine(RefreshAtEndOfFrame());
			}
		}

		private IEnumerator RefreshAtEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			m_refreshCoroutine = null;
			RefreshNow();
		}

		protected virtual void RefreshNow()
		{
			isDrawingSelectionPanel = true;
			selectionPanelContentManager.Clear();
			RefreshHeading();
			GetGroupNames(out var groupNames, out var numGroupless);
			AddQuestsToUI(groupNames, numGroupless);
			RepaintSelectedQuest();
			RefreshNavigableSelectables();
			m_justShown = false;
		}

		protected virtual void RefreshHeading()
		{
			if (entityImage != null)
			{
				entityImage.sprite = questJournal.image;
			}
			if (showDisplayNameInHeading && entityName != null && !StringField.IsNullOrEmpty(questJournal.displayName))
			{
				entityName.text = questJournal.displayName.value;
			}
		}

		protected virtual void GetGroupNames(out List<string> groupNames, out int numGroupless)
		{
			groupNames = new List<string>();
			numGroupless = 0;
			foreach (Quest quest in questJournal.questList)
			{
				if (quest == null)
				{
					continue;
				}
				QuestState state = quest.GetState();
				if (state != QuestState.WaitingToStart && (showCompletedQuests || !IsCompletedQuestState(state)))
				{
					string stringValue = StringField.GetStringValue(quest.group);
					if (string.IsNullOrEmpty(stringValue))
					{
						numGroupless++;
					}
					if (!string.IsNullOrEmpty(stringValue) && !groupNames.Contains(stringValue))
					{
						groupNames.Add(stringValue);
					}
				}
			}
			SortGroupNames(groupNames);
		}

		protected virtual void SortGroupNames(List<string> groupNames)
		{
			if (m_sortAlphabetically)
			{
				groupNames.Sort();
			}
		}

		protected virtual void SortQuests(List<Quest> quests)
		{
			if (m_sortAlphabetically)
			{
				quests.Sort((Quest x, Quest y) => string.Compare(StringField.GetStringValue(x.title), StringField.GetStringValue(y.title)));
			}
		}

		protected virtual bool IsCompletedQuestState(QuestState questState)
		{
			if (questState != QuestState.Successful && questState != QuestState.Failed)
			{
				return questState == QuestState.Abandoned;
			}
			return true;
		}

		protected virtual void AddQuestsToUI(List<string> groupNames, int numGroupless)
		{
			List<Quest> quests = new List<Quest>(questJournal.questList);
			SortQuests(quests);
			AddGroupedQuestsToUI(quests, groupNames);
			if (numGroupless > 0)
			{
				AddQuestsToUI(quests, string.Empty, questSelectionContentContainer);
			}
		}

		protected virtual void AddGroupedQuestsToUI(List<Quest> quests, List<string> groupNames)
		{
			foreach (string groupName in groupNames)
			{
				AddQuestGroupToUI(quests, groupName);
			}
		}

		protected void AddQuestGroupToUI(List<Quest> quests, string groupName)
		{
			UnityUIFoldoutTemplate groupFoldout = Object.Instantiate(questGroupTemplate);
			selectionPanelContentManager.Add(groupFoldout, questSelectionContentContainer);
			groupFoldout.Assign(groupName, IsGroupExpanded(groupName));
			if (alwaysExpandAllGroups)
			{
				groupFoldout.foldoutButton.interactable = false;
			}
			else
			{
				groupFoldout.foldoutButton.interactable = true;
				groupFoldout.foldoutButton.onClick.AddListener(() =>
				{
					OnClickGroup(groupName, groupFoldout);
				});
			}
			AddQuestsToUI(quests, groupName, groupFoldout.interiorPanel);
		}

		protected virtual void AddGrouplessQuestsToUI()
		{
			foreach (Quest quest in questJournal.questList)
			{
				if (quest.GetState() != QuestState.WaitingToStart && string.IsNullOrEmpty(StringField.GetStringValue(quest.group)))
				{
					UnityUIQuestNameButtonTemplate unityUIQuestNameButtonTemplate = Object.Instantiate(GetQuestNameTemplateForState(quest.GetState()));
					unityUIQuestNameButtonTemplate.Assign(quest, OnToggleTracking);
					selectionPanelContentManager.Add(unityUIQuestNameButtonTemplate, questSelectionContentContainer);
					Quest target = quest;
					SetupQuestNameUIEvents(unityUIQuestNameButtonTemplate.buttonTemplate.button, target);
				}
			}
		}

		protected virtual void AddQuestsToUI(List<Quest> quests, string requiredGroupName, RectTransform container)
		{
			AddQuestsToUI(quests, requiredGroupName, container, onlyAddActive: true);
			AddQuestsToUI(quests, requiredGroupName, container, onlyAddActive: false);
		}

		protected virtual void AddQuestsToUI(List<Quest> quests, string requiredGroupName, RectTransform container, bool onlyAddActive)
		{
			foreach (Quest quest in quests)
			{
				if (!(quest == null))
				{
					QuestState state = quest.GetState();
					if (state != QuestState.WaitingToStart && (showCompletedQuests || !IsCompletedQuestState(state)) && (!onlyAddActive || state == QuestState.Active) && (onlyAddActive || state != QuestState.Active) && string.Equals(StringField.GetStringValue(quest.group), requiredGroupName))
					{
						AddQuestToUI(quest, container);
					}
				}
			}
		}

		protected virtual void AddQuestToUI(Quest quest, RectTransform container)
		{
			if (quest == null || container == null)
			{
				return;
			}
			if (!showQuestsThatHaveNoContent)
			{
				List<QuestContent> questContents = GetQuestContents(quest);
				if (questContents == null || questContents.Count <= 1)
				{
					return;
				}
			}
			UnityUIQuestNameButtonTemplate unityUIQuestNameButtonTemplate = Object.Instantiate(GetQuestNameTemplateForState(quest.GetState()));
			unityUIQuestNameButtonTemplate.Assign(quest, OnToggleTracking);
			selectionPanelContentManager.Add(unityUIQuestNameButtonTemplate, container);
			SetupQuestNameUIEvents(unityUIQuestNameButtonTemplate.buttonTemplate.button, quest);
			if ((showFirstQuestDetailsOnOpen && m_justShown) || quest == selectedQuest)
			{
				if (m_justToggledTracking)
				{
					m_justToggledTracking = false;
					UIUtility.Select(unityUIQuestNameButtonTemplate.trackToggleTemplate.toggle);
				}
				else
				{
					UIUtility.Select(unityUIQuestNameButtonTemplate.buttonTemplate.button);
				}
			}
		}

		private void SetupQuestNameUIEvents(Button button, Quest target)
		{
			if (button == null || target == null)
			{
				return;
			}
			button.onClick.AddListener(() =>
			{
				OnClickQuest(target);
			});
			if (showDetailsOnFocus)
			{
				EventTrigger eventTrigger = button.GetComponent<EventTrigger>();
				if (eventTrigger == null)
				{
					eventTrigger = button.gameObject.AddComponent<EventTrigger>();
				}
				EventTrigger.Entry entry = new EventTrigger.Entry();
				entry.eventID = EventTriggerType.PointerEnter;
				entry.callback.AddListener((BaseEventData eventData) =>
				{
					OnClickQuest(target);
				});
				eventTrigger.triggers.Add(entry);
				entry = new EventTrigger.Entry();
				entry.eventID = EventTriggerType.Select;
				entry.callback.AddListener((BaseEventData eventData) =>
				{
					OnClickQuest(target);
				});
				eventTrigger.triggers.Add(entry);
			}
		}

		private UnityUIQuestNameButtonTemplate GetQuestNameTemplateForState(QuestState state)
		{
			if (state != QuestState.Active)
			{
				return completedQuestNameTemplate;
			}
			return activeQuestNameTemplate;
		}

		protected virtual void OnClickGroup(string groupName, UnityUIFoldoutTemplate groupFoldout)
		{
			ToggleGroup(groupName);
			groupFoldout.ToggleInterior();
		}

		protected virtual void OnClickQuest(Quest quest)
		{
			SelectQuest(quest);
		}

		public virtual void SelectQuest(Quest quest)
		{
			selectedQuest = quest;
			RepaintSelectedQuest();
		}

		protected virtual void RepaintSelectedQuest()
		{
			if (!m_hasInitialized)
			{
				return;
			}
			isDrawingSelectionPanel = false;
			currentContentManager.Clear();
			currentIconList = null;
			currentButtonList = null;
			if (abandonButtonTemplate != null)
			{
				abandonButtonTemplate.gameObject.SetActive(value: false);
			}
			if (selectedQuest != null)
			{
				List<QuestContent> questContents = GetQuestContents(selectedQuest);
				AddContents(questContents);
				bool flag = selectedQuest.GetState() == QuestState.Active;
				bool active = (showTrackButtonInDetails & flag) && selectedQuest.isTrackable;
				bool active2 = selectedQuest.isAbandonable && (flag || selectedQuest.GetState() == QuestState.Abandoned);
				if (trackButtonTemplate != null)
				{
					trackButtonTemplate.gameObject.SetActive(active);
				}
				if (abandonButtonTemplate != null)
				{
					abandonButtonTemplate.gameObject.SetActive(active2);
				}
				if (m_questDetailsButtonContainer != null)
				{
					m_questDetailsButtonContainer.transform.SetAsLastSibling();
				}
				if (m_questDetailsButtonContainer == null)
				{
					m_questDetailsButtonContainer = null;
				}
			}
			isDrawingSelectionPanel = true;
			RefreshNavigableSelectables();
		}

		protected virtual List<QuestContent> GetQuestContents(Quest quest)
		{
			List<QuestContent> list = quest.GetContentList(QuestContentCategory.Journal);
			if (list.Count == 0 && showDialogueContentIfNoJournalContent)
			{
				list = quest.GetContentList(QuestContentCategory.Dialogue);
				if (list.Count == 0 && showOfferContentIfNoJournalOrDialogueContent)
				{
					list = quest.offerContentList;
				}
			}
			return list;
		}

		public void OnToggleTracking(bool value, object data)
		{
			Quest quest = data as Quest;
			if (!(quest == null))
			{
				selectedQuest = quest;
				quest.showInTrackHUD = value;
				m_justToggledTracking = true;
				QuestMachineMessages.RefreshUIs(quest);
			}
		}

		public void ToggleTracking()
		{
			if (selectedQuest != null && selectedQuest.isTrackable)
			{
				OnToggleTracking(!selectedQuest.showInTrackHUD, selectedQuest);
			}
		}

		public void OpenAbandonQuestConfirmationDialog()
		{
			if (!(abandonQuestPanel == null) && !(selectedQuest == null))
			{
				if (abandonQuestNameText != null)
				{
					abandonQuestNameText.text = StringField.GetStringValue(selectedQuest.title);
				}
				abandonQuestPanel.Open();
			}
		}

		public void ConfirmAbandonQuest()
		{
			if (!(questJournal == null))
			{
				questJournal.AbandonQuest(selectedQuest);
				Repaint();
			}
		}
	}
}
