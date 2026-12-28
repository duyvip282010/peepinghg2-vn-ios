using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class Quest : ScriptableObject
	{
		[Tooltip("Quest is a runtime instance, not an asset file.")]
		[SerializeField]
		private bool m_isInstance;

		[Tooltip("If a runtime instance, this is the original asset from which the instance was created.")]
		[SerializeField]
		private Quest m_originalAsset;

		[SerializeField]
		private int m_fileVersion;

		[Tooltip("Unique identifier for this quest.")]
		[SerializeField]
		private StringField m_id;

		[Tooltip("Title shown in UIs.")]
		[SerializeField]
		private StringField m_title;

		[Tooltip("Optional icon shown in UIs.")]
		[SerializeField]
		private Sprite m_icon;

		[Tooltip("Optional group under which to categorize this quest.")]
		[SerializeField]
		private StringField m_group;

		[Tooltip("Optional labels to assign to this quest for sorting and filtering.")]
		[SerializeField]
		private List<StringField> m_labels;

		[Tooltip("ID of the quest giver that offered this quest. Typically set on the quester's runtime instance of the quest when the quester accepts a quest.")]
		[SerializeField]
		private StringField m_questGiverID;

		[Tooltip("Allow the player to toggle tracking on and off.")]
		[SerializeField]
		private bool m_isTrackable;

		[Tooltip("Show in the quest HUD.")]
		[SerializeField]
		private bool m_showInTrackHUD;

		[Tooltip("Allow the player to abandon the quest.")]
		[SerializeField]
		private bool m_isAbandonable;

		[Tooltip("Keep in quest journal if abandoned.")]
		[SerializeField]
		private bool m_rememberIfAbandoned;

		[Tooltip("Delete when completed even if Quest Journal specifies Remember Completed Quests.")]
		[SerializeField]
		private bool m_deleteWhenComplete;

		[Tooltip("If specified, conditions that autostart the quest when true.")]
		[SerializeField]
		private QuestConditionSet m_autostartConditionSet;

		[Tooltip("Conditions that must be true before the quest can be offered.")]
		[SerializeField]
		private QuestConditionSet m_offerConditionSet;

		[Tooltip("Show this dialogue content when the offer conditions are unmet.")]
		[SerializeField]
		private List<QuestContent> m_offerConditionsUnmetContentList;

		[Tooltip("Show this dialogue content to offer the quest.")]
		[SerializeField]
		private List<QuestContent> m_offerContentList;

		[Tooltip("No limit to number of times quest can be accepted.")]
		[SerializeField]
		private bool m_infinitelyRepeatable;

		[Tooltip("Max number of times this quest can be accepted.")]
		[SerializeField]
		private int m_maxTimes;

		[Tooltip("Number of times the quest has been accepted.")]
		[SerializeField]
		private int m_timesAccepted;

		[Tooltip("Minimum duration in seconds that must pass after quest acceptance to offer it again.")]
		[SerializeField]
		private float m_cooldownSeconds;

		[Tooltip("Seconds remaining until cooldown period is over.")]
		[SerializeField]
		private float m_cooldownSecondsRemaining;

		[Tooltip("Do not offer again if quester already has successful completion in its journal.")]
		[SerializeField]
		private bool m_noRepeatIfSuccessful;

		[Tooltip("Save counters, node states, & indicator states if waiting to start. Normally omitted to reduce save file size/time.")]
		[SerializeField]
		private bool m_saveAllIfWaitingToStart;

		[Tooltip("The current state of the quest.")]
		[SerializeField]
		private QuestState m_state;

		[Tooltip("State info, indexed by the int value of the QuestState enum.")]
		[SerializeField]
		private List<QuestStateInfo> m_stateInfoList;

		[Tooltip("Counters defined for this quest.")]
		[SerializeField]
		private List<QuestCounter> m_counterList;

		[Tooltip("All quest nodes in this quest.")]
		[SerializeField]
		private List<QuestNode> m_nodeList;

		[Tooltip("Text table that will be assigned by default to all quest content fields.")]
		[SerializeField]
		private TextTable m_textTable;

		[HideInInspector]
		[SerializeField]
		private string m_goalEntityTypeName;

		[HideInInspector]
		[SerializeField]
		private int m_nextContentID;

		[NonSerialized]
		private float m_timeCooldownLastChecked;

		[NonSerialized]
		private TagDictionary m_tagDictionary = new TagDictionary();

		[NonSerialized]
		private Dictionary<string, QuestIndicatorState> m_questIndicatorStates = new Dictionary<string, QuestIndicatorState>();

		[NonSerialized]
		private HashSet<string> m_speakers = new HashSet<string>();

		[NonSerialized]
		private Dictionary<int, QuestContent> m_questContentByID = new Dictionary<int, QuestContent>();

		private QuestParticipantTextInfo m_currentSpeaker;

		public bool isInstance
		{
			get
			{
				return m_isInstance;
			}
			set
			{
				m_isInstance = value;
			}
		}

		public bool isAsset
		{
			get
			{
				return !isInstance;
			}
			set
			{
				isInstance = !value;
			}
		}

		public Quest originalAsset
		{
			get
			{
				if (!isInstance)
				{
					return this;
				}
				return m_originalAsset;
			}
			set
			{
				m_originalAsset = value;
			}
		}

		public int fileVersion
		{
			get
			{
				return m_fileVersion;
			}
			set
			{
				m_fileVersion = value;
			}
		}

		public bool isProcedurallyGenerated
		{
			get
			{
				if (isInstance)
				{
					return originalAsset == null;
				}
				return false;
			}
		}

		public TextTable textTable => m_textTable;

		public StringField id
		{
			get
			{
				return m_id;
			}
			set
			{
				m_id = value;
			}
		}

		public StringField title
		{
			get
			{
				return m_title;
			}
			set
			{
				m_title = value;
			}
		}

		public Sprite icon
		{
			get
			{
				return m_icon;
			}
			set
			{
				m_icon = value;
			}
		}

		public StringField group
		{
			get
			{
				return m_group;
			}
			set
			{
				m_group = value;
			}
		}

		public List<StringField> labels
		{
			get
			{
				return m_labels;
			}
			set
			{
				m_labels = value;
			}
		}

		public StringField questGiverID
		{
			get
			{
				return m_questGiverID;
			}
			set
			{
				m_questGiverID = value;
			}
		}

		public string questerID => tagDictionary.GetTagValue("{QUESTERID}", string.Empty);

		public string greeterID
		{
			get
			{
				return tagDictionary.GetTagValue("{GREETERID}", string.Empty);
			}
			set
			{
				tagDictionary.SetTag("{GREETERID}", value);
			}
		}

		public string greeter
		{
			get
			{
				return tagDictionary.GetTagValue("{GREETER}", string.Empty);
			}
			set
			{
				tagDictionary.SetTag("{GREETER}", value);
			}
		}

		public bool isTrackable
		{
			get
			{
				return m_isTrackable;
			}
			set
			{
				m_isTrackable = value;
			}
		}

		public bool showInTrackHUD
		{
			get
			{
				return m_showInTrackHUD;
			}
			set
			{
				m_showInTrackHUD = value;
				QuestMachineMessages.QuestTrackToggleChanged(this, id, value);
			}
		}

		public bool isAbandonable
		{
			get
			{
				return m_isAbandonable;
			}
			set
			{
				m_isAbandonable = value;
			}
		}

		public bool rememberIfAbandoned
		{
			get
			{
				return m_rememberIfAbandoned;
			}
			set
			{
				m_rememberIfAbandoned = value;
			}
		}

		public bool deleteWhenComplete
		{
			get
			{
				return m_deleteWhenComplete;
			}
			set
			{
				m_deleteWhenComplete = value;
			}
		}

		public QuestConditionSet autostartConditionSet
		{
			get
			{
				return m_autostartConditionSet;
			}
			set
			{
				m_autostartConditionSet = value;
			}
		}

		public bool hasAutostartConditions => QuestConditionSet.ConditionCount(autostartConditionSet) > 0;

		public QuestConditionSet offerConditionSet
		{
			get
			{
				return m_offerConditionSet;
			}
			set
			{
				m_offerConditionSet = value;
			}
		}

		public bool hasOfferConditions => QuestConditionSet.ConditionCount(offerConditionSet) > 0;

		public bool canOffer
		{
			get
			{
				if ((!hasOfferConditions || offerConditionSet.areConditionsMet) && timesAccepted < maxTimes)
				{
					return cooldownSecondsRemaining <= 0f;
				}
				return false;
			}
		}

		public List<QuestContent> offerConditionsUnmetContentList
		{
			get
			{
				return m_offerConditionsUnmetContentList;
			}
			set
			{
				m_offerConditionsUnmetContentList = value;
			}
		}

		public List<QuestContent> offerContentList
		{
			get
			{
				return m_offerContentList;
			}
			set
			{
				m_offerContentList = value;
			}
		}

		public bool infinitelyRepeatable
		{
			get
			{
				return m_infinitelyRepeatable;
			}
			set
			{
				m_infinitelyRepeatable = value;
			}
		}

		public int maxTimes
		{
			get
			{
				if (!m_infinitelyRepeatable)
				{
					return m_maxTimes;
				}
				return int.MaxValue;
			}
			set
			{
				m_maxTimes = value;
			}
		}

		public int timesAccepted
		{
			get
			{
				return m_timesAccepted;
			}
			set
			{
				m_timesAccepted = value;
			}
		}

		public float cooldownSeconds
		{
			get
			{
				return m_cooldownSeconds;
			}
			set
			{
				m_cooldownSeconds = value;
			}
		}

		public float cooldownSecondsRemaining
		{
			get
			{
				return m_cooldownSecondsRemaining;
			}
			set
			{
				m_cooldownSecondsRemaining = value;
			}
		}

		public bool noRepeatIfSuccessful
		{
			get
			{
				return m_noRepeatIfSuccessful;
			}
			set
			{
				m_noRepeatIfSuccessful = value;
			}
		}

		public bool saveAllIfWaitingToStart
		{
			get
			{
				return m_saveAllIfWaitingToStart;
			}
			set
			{
				m_saveAllIfWaitingToStart = value;
			}
		}

		public List<QuestStateInfo> stateInfoList
		{
			get
			{
				return m_stateInfoList;
			}
			set
			{
				m_stateInfoList = value;
			}
		}

		public List<QuestCounter> counterList
		{
			get
			{
				return m_counterList;
			}
			set
			{
				m_counterList = value;
			}
		}

		public List<QuestNode> nodeList
		{
			get
			{
				return m_nodeList;
			}
			set
			{
				m_nodeList = value;
			}
		}

		public QuestNode startNode
		{
			get
			{
				if (m_nodeList == null || m_nodeList.Count <= 0)
				{
					return null;
				}
				return m_nodeList[0];
			}
		}

		public string goalEntityTypeName
		{
			get
			{
				return m_goalEntityTypeName;
			}
			set
			{
				m_goalEntityTypeName = value;
			}
		}

		public int nextContentID
		{
			get
			{
				return m_nextContentID;
			}
			set
			{
				m_nextContentID = value;
			}
		}

		public TagDictionary tagDictionary
		{
			get
			{
				return m_tagDictionary;
			}
			set
			{
				m_tagDictionary = value;
			}
		}

		public Dictionary<string, QuestIndicatorState> indicatorStates
		{
			get
			{
				return m_questIndicatorStates;
			}
			set
			{
				m_questIndicatorStates = value;
			}
		}

		public HashSet<string> speakers
		{
			get
			{
				return m_speakers;
			}
			set
			{
				m_speakers = value;
			}
		}

		public QuestParticipantTextInfo currentSpeaker
		{
			get
			{
				return m_currentSpeaker;
			}
			private set
			{
				m_currentSpeaker = value;
			}
		}

		public event QuestParameterDelegate questOfferable = delegate
		{
		};

		public event QuestParameterDelegate stateChanged = delegate
		{
		};

		public string GetEditorName()
		{
			if (!StringField.IsNullOrEmpty(title))
			{
				return title.value;
			}
			if (!StringField.IsNullOrEmpty(id))
			{
				return id.value;
			}
			return "Unnamed Quest";
		}

		public void Initialize()
		{
			int instanceID = GetInstanceID();
			id = new StringField("Quest" + instanceID);
			title = new StringField("Quest " + instanceID);
			icon = null;
			group = new StringField();
			labels = new List<StringField>();
			questGiverID = new StringField();
			isTrackable = true;
			showInTrackHUD = true;
			isAbandonable = false;
			rememberIfAbandoned = false;
			autostartConditionSet = new QuestConditionSet();
			offerConditionSet = new QuestConditionSet();
			offerConditionsUnmetContentList = new List<QuestContent>();
			offerContentList = new List<QuestContent>();
			maxTimes = 1;
			timesAccepted = 0;
			cooldownSeconds = 3600f;
			cooldownSecondsRemaining = 0f;
			m_state = QuestState.WaitingToStart;
			int num = Enum.GetNames(typeof(QuestState)).Length;
			stateInfoList = new List<QuestStateInfo>();
			for (int i = 0; i < num; i++)
			{
				stateInfoList.Add(new QuestStateInfo());
			}
			counterList = new List<QuestCounter>();
			QuestNode questNode = new QuestNode();
			questNode.InitializeAsStartNode(id.value);
			nodeList = new List<QuestNode>();
			nodeList.Add(questNode);
		}

		public Quest Clone()
		{
			Quest quest = UnityEngine.Object.Instantiate(this);
			SetRuntimeReferences();
			quest.isInstance = true;
			quest.originalAsset = originalAsset;
			quest.isAsset = false;
			quest.cooldownSecondsRemaining = 0f;
			autostartConditionSet.CloneSubassetsInto(quest.autostartConditionSet, this);
			offerConditionSet.CloneSubassetsInto(quest.offerConditionSet, this);
			quest.offerConditionsUnmetContentList = QuestSubasset.CloneList(offerConditionsUnmetContentList, this);
			quest.offerContentList = QuestSubasset.CloneList(offerContentList, this);
			QuestStateInfo.CloneSubassets(stateInfoList, quest.stateInfoList, this);
			QuestNode.CloneSubassets(nodeList, quest.nodeList, this);
			tagDictionary.CopyInto(quest.tagDictionary);
			quest.SetRuntimeReferences();
			return quest;
		}

		private void OnDestroy()
		{
			if (isInstance && Application.isPlaying)
			{
				QuestMachine.UnregisterQuestInstance(this);
				SetState(QuestState.Disabled);
				if (autostartConditionSet != null)
				{
					autostartConditionSet.DestroySubassets();
				}
				if (offerConditionSet != null)
				{
					offerConditionSet.DestroySubassets();
				}
				QuestSubasset.DestroyList(offerConditionsUnmetContentList);
				QuestSubasset.DestroyList(offerContentList);
				QuestStateInfo.DestroyListSubassets(stateInfoList);
				QuestNode.DestroyListSubassets(nodeList);
			}
		}

		public static void DestroyInstance(Quest quest)
		{
			if (quest != null && quest.isInstance)
			{
				if (quest.GetState() != QuestState.Disabled)
				{
					quest.SetState(QuestState.Disabled);
				}
				UnityEngine.Object.Destroy(quest);
			}
		}

		private void OnEnable()
		{
			SetRuntimeReferences();
		}

		public void SetRuntimeReferences()
		{
			if (Application.isPlaying)
			{
				m_timeCooldownLastChecked = GameTime.time;
			}
			if (autostartConditionSet != null)
			{
				autostartConditionSet.SetRuntimeReferences(this, null);
			}
			if (offerConditionSet != null)
			{
				offerConditionSet.SetRuntimeReferences(this, null);
			}
			QuestContent.SetRuntimeReferences(offerConditionsUnmetContentList, this, null);
			QuestContent.SetRuntimeReferences(offerContentList, this, null);
			if (counterList != null)
			{
				for (int i = 0; i < counterList.Count; i++)
				{
					counterList[i].SetRuntimeReferences(this);
				}
			}
			if (stateInfoList != null)
			{
				for (int j = 0; j < stateInfoList.Count; j++)
				{
					QuestStateInfo.GetStateInfo(stateInfoList, (QuestState)j)?.SetRuntimeReferences(this, null);
				}
			}
			if (nodeList != null)
			{
				for (int k = 0; k < nodeList.Count; k++)
				{
					if (nodeList[k] != null)
					{
						nodeList[k].InitializeRuntimeReferences(this);
					}
				}
				for (int l = 0; l < nodeList.Count; l++)
				{
					if (nodeList[l] != null)
					{
						nodeList[l].ConnectRuntimeNodeReferences();
					}
				}
				for (int m = 0; m < nodeList.Count; m++)
				{
					if (nodeList[m] != null)
					{
						nodeList[m].SetRuntimeNodeReferences();
					}
				}
			}
			RecordSpeakersUsedInQuestAndAnyNodes();
			QuestMachineTags.AddTagsToDictionary(tagDictionary, title);
			QuestMachineTags.AddTagsToDictionary(tagDictionary, group);
			if (!StringField.IsNullOrEmpty(questGiverID))
			{
				tagDictionary.SetTag("{QUESTGIVERID}", questGiverID);
			}
		}

		private void RecordSpeakersUsedInQuestAndAnyNodes()
		{
			if (speakers == null)
			{
				speakers = new HashSet<string>();
			}
			speakers.Clear();
			if (!StringField.IsNullOrEmpty(questGiverID))
			{
				speakers.Add(StringField.GetStringValue(questGiverID));
			}
			if (nodeList == null)
			{
				return;
			}
			for (int i = 0; i < nodeList.Count; i++)
			{
				if (nodeList[i] != null)
				{
					string stringValue = StringField.GetStringValue(nodeList[i].speaker);
					if (!string.IsNullOrEmpty(stringValue) && !speakers.Contains(stringValue))
					{
						speakers.Add(stringValue);
					}
				}
			}
		}

		public void AssignQuestGiver(QuestParticipantTextInfo questGiverTextInfo)
		{
			if (questGiverTextInfo != null)
			{
				questGiverID = questGiverTextInfo.id;
				if (!StringField.IsNullOrEmpty(questGiverTextInfo.id))
				{
					speakers.Add(StringField.GetStringValue(questGiverTextInfo.id));
				}
				QuestMachineTags.AddTagValuesToDictionary(tagDictionary, questGiverTextInfo.textTable);
				tagDictionary.SetTag("{QUESTGIVERID}", questGiverTextInfo.id);
				tagDictionary.SetTag("{QUESTGIVER}", questGiverTextInfo.displayName);
			}
		}

		public void AssignQuester(QuestParticipantTextInfo questerTextInfo)
		{
			if (questerTextInfo != null && !StringField.IsNullOrEmpty(questerTextInfo.id))
			{
				tagDictionary.SetTag("{QUESTERID}", questerTextInfo.id);
				tagDictionary.SetTag("{QUESTER}", questerTextInfo.displayName);
			}
		}

		public void RuntimeStartup()
		{
			if (Application.isPlaying)
			{
				SetState(m_state, !QuestMachine.isLoadingGame);
			}
		}

		public void SetStartChecking(bool enable)
		{
			if (!Application.isPlaying || isAsset)
			{
				return;
			}
			if (enable)
			{
				SetRandomCounterValues();
				if (hasAutostartConditions)
				{
					autostartConditionSet.StartChecking(Autostart);
				}
				if (GetState() == QuestState.WaitingToStart)
				{
					if (hasOfferConditions)
					{
						offerConditionSet.StartChecking(BecomeOfferable);
					}
					else
					{
						BecomeOfferable();
					}
				}
			}
			else
			{
				if (hasAutostartConditions)
				{
					autostartConditionSet.StopChecking();
				}
				if (hasOfferConditions)
				{
					offerConditionSet.StopChecking();
				}
			}
		}

		public void ResetStartConditions()
		{
			if (Application.isPlaying)
			{
				autostartConditionSet.ResetConditions();
				offerConditionSet.ResetConditions();
			}
		}

		private void Autostart()
		{
			SetState(QuestState.Active);
		}

		public void BecomeOfferable()
		{
			if (QuestMachine.allowExceptions)
			{
				if (GetState() != QuestState.WaitingToStart)
				{
					SetState(QuestState.WaitingToStart);
				}
				questOfferable(this);
				SetQuestIndicatorState(questGiverID, QuestIndicatorState.Offer);
				return;
			}
			try
			{
				if (GetState() != QuestState.WaitingToStart)
				{
					SetState(QuestState.WaitingToStart);
				}
				questOfferable(this);
				SetQuestIndicatorState(questGiverID, QuestIndicatorState.Offer);
			}
			catch (Exception exception)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogException(exception);
				}
			}
		}

		public void BecomeUnofferable()
		{
			if (QuestMachine.allowExceptions)
			{
				if (GetState() != QuestState.Disabled)
				{
					SetState(QuestState.Disabled);
				}
				SetQuestIndicatorState(questGiverID, QuestIndicatorState.None);
				return;
			}
			try
			{
				if (GetState() != QuestState.Disabled)
				{
					SetState(QuestState.Disabled);
				}
				SetQuestIndicatorState(questGiverID, QuestIndicatorState.None);
			}
			catch (Exception exception)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogException(exception);
				}
			}
		}

		public bool RecheckOfferConditions()
		{
			if (canOffer)
			{
				return offerConditionSet.RecheckConditions();
			}
			return false;
		}

		public void StartCooldown()
		{
			if (!(cooldownSeconds <= 0f))
			{
				cooldownSecondsRemaining = cooldownSeconds;
				m_timeCooldownLastChecked = GameTime.time;
			}
		}

		public void UpdateCooldown()
		{
			if (!(cooldownSecondsRemaining <= 0f))
			{
				float num = GameTime.time - m_timeCooldownLastChecked;
				m_timeCooldownLastChecked = GameTime.time;
				cooldownSecondsRemaining = Mathf.Max(0f, cooldownSecondsRemaining - num);
				if (cooldownSecondsRemaining <= 0f)
				{
					BecomeOfferable();
				}
			}
		}

		public QuestState GetState()
		{
			return m_state;
		}

		public void SetState(QuestState newState, bool informListeners = true)
		{
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: " + GetEditorName() + ".SetState(" + newState.ToString() + ", informListeners=" + informListeners + ")", this);
			}
			m_state = newState;
			if (m_state == QuestState.WaitingToStart)
			{
				ResetStartConditions();
			}
			SetStartChecking(m_state == QuestState.WaitingToStart);
			SetCounterListeners(m_state == QuestState.Active || (m_state == QuestState.WaitingToStart && (hasAutostartConditions || hasOfferConditions)));
			if (m_state != QuestState.Active)
			{
				StopNodeListeners();
			}
			if (!informListeners)
			{
				return;
			}
			ExecuteStateActions(m_state);
			QuestMachineMessages.QuestStateChanged(this, id, m_state);
			if (QuestMachine.allowExceptions)
			{
				stateChanged(this);
			}
			else
			{
				try
				{
					stateChanged(this);
				}
				catch (Exception exception)
				{
					if (Debug.isDebugBuild)
					{
						Debug.LogException(exception);
					}
				}
			}
			if (m_state == QuestState.Active && startNode != null)
			{
				startNode.SetState(QuestNodeState.Active);
			}
			if (m_state != QuestState.Active)
			{
				ClearQuestIndicatorStates();
			}
			if (m_state != QuestState.Successful && m_state != QuestState.Failed && m_state != QuestState.Abandoned)
			{
				return;
			}
			for (int i = 0; i < nodeList.Count; i++)
			{
				if (nodeList[i].GetState() == QuestNodeState.Active)
				{
					nodeList[i].SetState(QuestNodeState.Inactive);
				}
			}
			if (QuestMachineConfiguration.instance != null && QuestMachineConfiguration.instance.untrackCompletedQuests)
			{
				showInTrackHUD = false;
			}
		}

		public void SetStateRaw(QuestState state)
		{
			m_state = state;
		}

		public QuestStateInfo GetStateInfo(QuestState state)
		{
			if (stateInfoList == null)
			{
				return null;
			}
			return QuestStateInfo.GetStateInfo(stateInfoList, state);
		}

		private void StopNodeListeners()
		{
			if (nodeList == null)
			{
				return;
			}
			for (int i = 0; i < nodeList.Count; i++)
			{
				if (nodeList[i] != null)
				{
					nodeList[i].SetConditionChecking(enable: false);
				}
			}
		}

		public void ExecuteStateActions(QuestState state)
		{
			QuestStateInfo stateInfo = GetStateInfo(state);
			if (stateInfo == null || stateInfo.actionList == null)
			{
				return;
			}
			for (int i = 0; i < stateInfo.actionList.Count; i++)
			{
				if (stateInfo.actionList[i] != null)
				{
					stateInfo.actionList[i].Execute();
				}
			}
		}

		private void SetRandomCounterValues()
		{
			if (counterList == null)
			{
				return;
			}
			for (int i = 0; i < counterList.Count; i++)
			{
				QuestCounter questCounter = counterList[i];
				if (questCounter != null && questCounter.randomizeInitialValue)
				{
					questCounter.InitializeToRandomValue();
				}
			}
		}

		private void SetCounterListeners(bool enable)
		{
			if (counterList == null)
			{
				return;
			}
			for (int i = 0; i < counterList.Count; i++)
			{
				if (counterList[i] != null)
				{
					counterList[i].SetListeners(enable);
				}
			}
		}

		public QuestCounter GetCounter(int index)
		{
			if (counterList == null || 0 > index || index >= counterList.Count)
			{
				return null;
			}
			return counterList[index];
		}

		public QuestCounter GetCounter(string counterName)
		{
			if (counterList == null)
			{
				return null;
			}
			for (int i = 0; i < counterList.Count; i++)
			{
				QuestCounter questCounter = counterList[i];
				if (questCounter != null && object.Equals(questCounter.name, counterName))
				{
					return questCounter;
				}
			}
			return null;
		}

		public QuestCounter GetCounter(StringField counterName)
		{
			return GetCounter(StringField.GetStringValue(counterName));
		}

		public int GetCounterIndex(string counterName)
		{
			if (counterList == null)
			{
				return -1;
			}
			for (int i = 0; i < counterList.Count; i++)
			{
				QuestCounter questCounter = counterList[i];
				if (questCounter != null && object.Equals(questCounter.name, counterName))
				{
					return i;
				}
			}
			return -1;
		}

		public int GetCounterIndex(StringField counterName)
		{
			return GetCounterIndex(StringField.GetStringValue(counterName));
		}

		public QuestNode GetNode(string questNodeID)
		{
			if (string.IsNullOrEmpty(questNodeID) || nodeList == null)
			{
				return null;
			}
			return nodeList.Find((QuestNode x) => object.Equals(StringField.GetStringValue(x.id), questNodeID));
		}

		public QuestNode GetNode(StringField questNodeID)
		{
			return GetNode(StringField.GetStringValue(questNodeID));
		}

		public bool IsSpeakerQuestGiver(QuestParticipantTextInfo speaker)
		{
			if (speaker != null)
			{
				return object.Equals(speaker.id, questGiverID);
			}
			return true;
		}

		public bool HasContent(QuestContentCategory category, QuestParticipantTextInfo speaker = null)
		{
			bool flag = IsSpeakerQuestGiver(speaker);
			currentSpeaker = (flag ? null : speaker);
			QuestStateInfo stateInfo = GetStateInfo(GetState());
			if (flag && stateInfo.HasContent(category))
			{
				return true;
			}
			if (nodeList == null)
			{
				return false;
			}
			for (int i = 0; i < nodeList.Count; i++)
			{
				QuestNode questNode = nodeList[i];
				if (questNode != null && questNode.HasContent(category))
				{
					return true;
				}
			}
			return false;
		}

		public List<QuestContent> GetContentList(QuestContentCategory category, QuestParticipantTextInfo speaker = null)
		{
			List<QuestContent> list = new List<QuestContent>();
			currentSpeaker = (IsSpeakerQuestGiver(speaker) ? null : speaker);
			QuestStateInfo stateInfo = GetStateInfo(GetState());
			if (stateInfo != null)
			{
				AddToContentList(list, stateInfo.GetContentList(category));
			}
			if (nodeList != null)
			{
				for (int i = 0; i < nodeList.Count; i++)
				{
					List<QuestContent> list2 = nodeList[i]?.GetContentList(category);
					if (list2 != null)
					{
						AddToContentList(list, list2);
					}
				}
			}
			return list;
		}

		private void AddToContentList(List<QuestContent> contentList, List<QuestContent> add)
		{
			if (add == null)
			{
				return;
			}
			for (int i = 0; i < add.Count; i++)
			{
				QuestContent questContent = add[i];
				if (questContent == null)
				{
					continue;
				}
				if (questContent is LinkQuestContent)
				{
					QuestContent contentByID = GetContentByID((questContent as LinkQuestContent).linkedContentID);
					if (contentByID != null)
					{
						contentList.Add(contentByID);
					}
				}
				else
				{
					contentList.Add(questContent);
				}
			}
		}

		public void AssignContentID(QuestContent content)
		{
			if (!(content == null))
			{
				content.contentID = m_nextContentID++;
			}
		}

		public QuestContent GetContentByID(int contentID)
		{
			if (!m_questContentByID.TryGetValue(contentID, out var value))
			{
				value = FindContentByID(contentID);
				if (value != null)
				{
					m_questContentByID[contentID] = value;
				}
			}
			return value;
		}

		protected QuestContent FindContentByID(int contentID)
		{
			return FindContentByID(contentID, offerContentList) ?? FindContentByID(contentID, offerConditionsUnmetContentList) ?? FindContentByIDInMainQuest(contentID) ?? FindContentByIDInNodes(contentID);
		}

		protected QuestContent FindContentByID(int contentID, List<QuestContent> contentList)
		{
			if (contentList == null)
			{
				return null;
			}
			for (int i = 0; i < contentList.Count; i++)
			{
				QuestContent questContent = contentList[i];
				if (questContent != null && questContent.contentID == contentID)
				{
					return questContent;
				}
			}
			return null;
		}

		protected QuestContent FindContentByIDInStateInfo(int contentID, QuestStateInfo stateInfo)
		{
			if (stateInfo == null)
			{
				return null;
			}
			return FindContentByID(contentID, stateInfo.GetContentList(QuestContentCategory.Dialogue)) ?? FindContentByID(contentID, stateInfo.GetContentList(QuestContentCategory.Journal)) ?? FindContentByID(contentID, stateInfo.GetContentList(QuestContentCategory.HUD));
		}

		protected QuestContent FindContentByIDInMainQuest(int contentID)
		{
			for (int i = 0; i <= 4; i++)
			{
				QuestContent questContent = FindContentByIDInStateInfo(contentID, GetStateInfo((QuestState)i));
				if (questContent != null)
				{
					return questContent;
				}
			}
			return null;
		}

		protected QuestContent FindContentByIDInNodes(int contentID)
		{
			for (int i = 0; i < nodeList.Count; i++)
			{
				QuestNode questNode = nodeList[i];
				if (questNode != null)
				{
					QuestContent questContent = FindContentByIDInStateInfo(contentID, questNode.GetStateInfo(QuestNodeState.Inactive)) ?? FindContentByIDInStateInfo(contentID, questNode.GetStateInfo(QuestNodeState.Active)) ?? FindContentByIDInStateInfo(contentID, questNode.GetStateInfo(QuestNodeState.True));
					if (questContent != null)
					{
						return questContent;
					}
				}
			}
			return null;
		}

		public void SetQuestIndicatorState(string entityID, QuestIndicatorState questIndicatorState)
		{
			if (!string.IsNullOrEmpty(entityID))
			{
				if (!indicatorStates.ContainsKey(entityID))
				{
					indicatorStates.Add(entityID, QuestIndicatorState.None);
				}
				indicatorStates[entityID] = questIndicatorState;
				MessageSystem.SendMessageWithTarget(this, entityID, "Set Indicator State", id, questIndicatorState);
			}
		}

		public void SetQuestIndicatorState(StringField entityID, QuestIndicatorState questIndicatorState)
		{
			SetQuestIndicatorState(StringField.GetStringValue(entityID), questIndicatorState);
		}

		public QuestIndicatorState GetQuestIndicatorState(string entityID)
		{
			if (!string.IsNullOrEmpty(entityID) && indicatorStates.ContainsKey(entityID))
			{
				return indicatorStates[entityID];
			}
			return QuestIndicatorState.None;
		}

		public QuestIndicatorState GetQuestIndicatorState(StringField entityID)
		{
			return GetQuestIndicatorState(StringField.GetStringValue(entityID));
		}

		public void ClearQuestIndicatorStates()
		{
			if (indicatorStates == null)
			{
				return;
			}
			foreach (KeyValuePair<string, QuestIndicatorState> indicatorState in indicatorStates)
			{
				MessageSystem.SendMessageWithTarget(this, indicatorState.Key, "Set Indicator State", id, QuestIndicatorState.None);
			}
			indicatorStates.Clear();
			QuestMachineMessages.RefreshIndicators(questGiverID);
		}

		public void CompressGeneratedContent()
		{
			if (!isProcedurallyGenerated || (GetState() != QuestState.Successful && GetState() != QuestState.Failed))
			{
				return;
			}
			CompressGeneratedContent(autostartConditionSet);
			CompressGeneratedContent(offerConditionSet);
			CompressGeneratedContent(offerConditionsUnmetContentList);
			CompressGeneratedContent(offerContentList);
			int num = Enum.GetNames(typeof(QuestState)).Length;
			for (int i = 0; i < num; i++)
			{
				if (i == 2 || i == 3)
				{
					continue;
				}
				QuestStateInfo stateInfo = QuestStateInfo.GetStateInfo(stateInfoList, (QuestNodeState)i);
				if (stateInfo != null)
				{
					stateInfo.DestroySubassets();
					stateInfo.actionList.Clear();
					for (int j = 0; j < stateInfo.categorizedContentList.Count; j++)
					{
						stateInfo.categorizedContentList[j].contentList.Clear();
					}
				}
			}
			for (int k = 0; k < nodeList.Count; k++)
			{
				QuestNode questNode = nodeList[k];
				if (questNode == null)
				{
					continue;
				}
				CompressGeneratedContent(questNode.conditionSet);
				int num2 = Enum.GetNames(typeof(QuestNodeState)).Length;
				for (int l = 0; l < num2; l++)
				{
					if (l == 2)
					{
						continue;
					}
					QuestStateInfo stateInfo2 = QuestStateInfo.GetStateInfo(stateInfoList, (QuestNodeState)l);
					if (stateInfo2 != null)
					{
						stateInfo2.DestroySubassets();
						stateInfo2.actionList.Clear();
						for (int m = 0; m < stateInfo2.categorizedContentList.Count; m++)
						{
							stateInfo2.categorizedContentList[m].contentList.Clear();
						}
					}
				}
			}
		}

		private void CompressGeneratedContent(QuestConditionSet conditionSet)
		{
			conditionSet.DestroySubassets();
			conditionSet.conditionList.Clear();
		}

		private void CompressGeneratedContent(List<QuestContent> contentList)
		{
			QuestSubasset.DestroyList(contentList);
			contentList.Clear();
		}
	}
}
