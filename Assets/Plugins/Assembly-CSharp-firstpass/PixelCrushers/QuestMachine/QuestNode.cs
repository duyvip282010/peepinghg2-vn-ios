using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestNode
	{
		[Tooltip("Internal ID of the quest node, used to reference quest nodes in scripts.")]
		[SerializeField]
		private StringField m_id = new StringField();

		[Tooltip("Internal name of the quest node for the designer's reference. Not seen by the player.")]
		[SerializeField]
		private StringField m_internalName = new StringField();

		[Tooltip("Type of node, which determines some of its behavior.")]
		[SerializeField]
		private QuestNodeType m_nodeType;

		[Tooltip("Completion of this quest node is optional.")]
		[SerializeField]
		private bool m_isOptional;

		[Tooltip("The current state of the quest node.")]
		[SerializeField]
		private QuestNodeState m_state;

		[Tooltip("Speaker of this node's dialogue content. If unassigned, the quest giver is the speaker.")]
		[SerializeField]
		private StringField m_speaker = new StringField();

		[Tooltip("Info (actions & UI content) for a specific quest state, indexed by the int value of the QuestState enum.")]
		[SerializeField]
		private List<QuestStateInfo> m_stateInfoList = new List<QuestStateInfo>();

		[Tooltip("Conditions required for the node's state to become true.")]
		[SerializeField]
		private QuestConditionSet m_conditionSet = new QuestConditionSet();

		[HideInInspector]
		[SerializeField]
		private List<int> m_childIndexList = new List<int>();

		[HideInInspector]
		[SerializeField]
		private Rect m_canvasRect;

		[NonSerialized]
		private TagDictionary m_tagDictionary = new TagDictionary();

		[NonSerialized]
		private Quest m_quest;

		[NonSerialized]
		public List<QuestNode> m_childList;

		[NonSerialized]
		private List<QuestNode> m_parentList;

		[NonSerialized]
		private List<QuestNode> m_optionalParentList;

		[NonSerialized]
		private List<QuestNode> m_nonoptionalParentList;

		private bool m_isCheckingConditions;

		public const float DefaultNodeWidth = 120f;

		public const float DefaultNodeHeight = 48f;

		public const float ShortNodeHeight = 35f;

		public const float DefaultStartNodeX = 200f;

		public const float DefaultStartNodeY = 20f;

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

		public StringField internalName
		{
			get
			{
				return m_internalName;
			}
			set
			{
				m_internalName = value;
			}
		}

		public QuestNodeType nodeType
		{
			get
			{
				return m_nodeType;
			}
			set
			{
				m_nodeType = value;
			}
		}

		public bool isEndNodeType
		{
			get
			{
				if (nodeType != QuestNodeType.Success)
				{
					return nodeType == QuestNodeType.Failure;
				}
				return true;
			}
		}

		public bool isConnectionNodeType => !isEndNodeType;

		public bool isOptional
		{
			get
			{
				return m_isOptional;
			}
			set
			{
				m_isOptional = value;
			}
		}

		public StringField speaker
		{
			get
			{
				return m_speaker;
			}
			set
			{
				m_speaker = value;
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

		public QuestConditionSet conditionSet
		{
			get
			{
				return m_conditionSet;
			}
			set
			{
				m_conditionSet = value;
			}
		}

		public List<int> childIndexList
		{
			get
			{
				return m_childIndexList;
			}
			set
			{
				m_childIndexList = value;
			}
		}

		public Quest quest
		{
			get
			{
				return m_quest;
			}
			set
			{
				m_quest = value;
			}
		}

		public List<QuestNode> childList
		{
			get
			{
				return m_childList;
			}
			set
			{
				m_childList = value;
			}
		}

		public List<QuestNode> parentList
		{
			get
			{
				return m_parentList;
			}
			set
			{
				m_parentList = value;
			}
		}

		public List<QuestNode> optionalParentList
		{
			get
			{
				return m_optionalParentList;
			}
			set
			{
				m_optionalParentList = value;
			}
		}

		public List<QuestNode> nonoptionalParentList
		{
			get
			{
				return m_nonoptionalParentList;
			}
			set
			{
				m_nonoptionalParentList = value;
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

		public Rect canvasRect
		{
			get
			{
				return m_canvasRect;
			}
			set
			{
				m_canvasRect = value;
			}
		}

		public event QuestNodeParameterDelegate stateChanged = delegate
		{
		};

		public string GetEditorName()
		{
			if (!StringField.IsNullOrEmpty(internalName))
			{
				return internalName.value;
			}
			if (!StringField.IsNullOrEmpty(id))
			{
				return id.value;
			}
			return "Node";
		}

		public QuestNode()
		{
		}

		public QuestNode(StringField id, StringField internalName, QuestNodeType nodeType, bool isOptional = false)
		{
			m_id = id;
			m_internalName = internalName;
			m_nodeType = nodeType;
			m_isOptional = isOptional;
		}

		public void InitializeAsStartNode(string questID)
		{
			id = new StringField(questID + ".start");
			internalName = new StringField("Start");
			nodeType = QuestNodeType.Start;
			m_state = QuestNodeState.Inactive;
			stateInfoList = new List<QuestStateInfo>();
			canvasRect = new Rect(200f, 20f, 120f, 48f);
		}

		public void CloneSubassetsInto(QuestNode copy, Quest quest = null)
		{
			if (copy != null)
			{
				conditionSet.CloneSubassetsInto(copy.conditionSet, quest);
				QuestStateInfo.CloneSubassets(stateInfoList, copy.stateInfoList, quest);
				tagDictionary.CopyInto(copy.tagDictionary);
			}
		}

		public static void CloneSubassets(List<QuestNode> original, List<QuestNode> copy, Quest quest = null)
		{
			if (original == null || copy == null || copy.Count != original.Count)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestNode.CloneSubassets() failed because copy or original is invalid.");
				}
				return;
			}
			for (int i = 0; i < original.Count; i++)
			{
				if (original[i] != null)
				{
					original[i].CloneSubassetsInto(copy[i], quest);
				}
			}
		}

		public void DestroySubassets()
		{
			if (conditionSet != null)
			{
				conditionSet.DestroySubassets();
			}
			QuestStateInfo.DestroyListSubassets(stateInfoList);
		}

		public static void DestroyListSubassets(List<QuestNode> nodes)
		{
			if (nodes == null)
			{
				return;
			}
			for (int i = 0; i < nodes.Count; i++)
			{
				if (nodes[i] != null)
				{
					nodes[i].DestroySubassets();
				}
			}
		}

		public void InitializeRuntimeReferences(Quest quest)
		{
			this.quest = quest;
			if (conditionSet != null)
			{
				conditionSet.SetRuntimeReferences(quest, this);
			}
			if (quest.nodeList != null)
			{
				childList = new List<QuestNode>();
				for (int i = 0; i < childIndexList.Count; i++)
				{
					int num = childIndexList[i];
					if (0 <= num && num < quest.nodeList.Count)
					{
						childList.Add(quest.nodeList[num]);
					}
				}
			}
			parentList = new List<QuestNode>();
			optionalParentList = new List<QuestNode>();
			nonoptionalParentList = new List<QuestNode>();
		}

		public void ConnectRuntimeNodeReferences()
		{
			if (childList == null)
			{
				return;
			}
			for (int i = 0; i < childList.Count; i++)
			{
				if (childList[i] != null)
				{
					childList[i].SetParent(this);
				}
			}
		}

		private void SetParent(QuestNode parent)
		{
			if (parent == null)
			{
				return;
			}
			if (parentList == null)
			{
				parentList = new List<QuestNode>();
			}
			parentList.Add(parent);
			if (parent.isOptional)
			{
				if (optionalParentList == null)
				{
					optionalParentList = new List<QuestNode>();
				}
				optionalParentList.Add(parent);
			}
			else
			{
				if (nonoptionalParentList == null)
				{
					nonoptionalParentList = new List<QuestNode>();
				}
				nonoptionalParentList.Add(parent);
			}
			parent.stateChanged -= OnParentStateChange;
			parent.stateChanged += OnParentStateChange;
		}

		public void SetRuntimeNodeReferences()
		{
			int num = Enum.GetNames(typeof(QuestNodeState)).Length;
			for (int i = 0; i < num; i++)
			{
				QuestStateInfo.GetStateInfo(stateInfoList, (QuestNodeState)i)?.SetRuntimeReferences(quest, this);
			}
		}

		public QuestNodeState GetState()
		{
			return m_state;
		}

		public void SetState(QuestNodeState newState, bool informListeners = true)
		{
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: " + ((quest != null) ? quest.GetEditorName() : "Quest") + "." + GetEditorName() + ".SetState(" + newState.ToString() + ")", quest);
			}
			if (newState == QuestNodeState.Inactive || (m_state == QuestNodeState.True && newState == QuestNodeState.Active))
			{
				ResetConditions();
			}
			m_state = newState;
			if (!informListeners)
			{
				SetConditionChecking(newState == QuestNodeState.Active);
				return;
			}
			QuestStateInfo stateInfo = GetStateInfo(m_state);
			if (stateInfo != null && stateInfo.actionList != null)
			{
				for (int i = 0; i < stateInfo.actionList.Count; i++)
				{
					if (!(stateInfo.actionList[i] == null))
					{
						stateInfo.actionList[i].Execute();
					}
				}
			}
			SetConditionChecking(newState == QuestNodeState.Active);
			QuestMachineMessages.QuestNodeStateChanged(this, quest.id, id, m_state);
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
			switch (m_state)
			{
			case QuestNodeState.Active:
				if (nodeType != QuestNodeType.Condition)
				{
					SetState(QuestNodeState.True);
				}
				break;
			case QuestNodeState.True:
				switch (nodeType)
				{
				case QuestNodeType.Success:
					if (quest != null)
					{
						quest.SetState(QuestState.Successful);
					}
					break;
				case QuestNodeType.Failure:
					if (quest != null)
					{
						quest.SetState(QuestState.Failed);
					}
					break;
				}
				break;
			}
		}

		public void SetStateRaw(QuestNodeState state)
		{
			m_state = state;
		}

		public QuestStateInfo GetStateInfo(QuestNodeState state)
		{
			if (stateInfoList == null)
			{
				return null;
			}
			return QuestStateInfo.GetStateInfo(stateInfoList, state);
		}

		public void SetConditionChecking(bool enable)
		{
			if (Application.isPlaying && (!enable || !m_isCheckingConditions) && (enable || m_isCheckingConditions) && isConnectionNodeType && conditionSet != null)
			{
				m_isCheckingConditions = enable;
				if (enable)
				{
					conditionSet.StartChecking(OnConditionsTrue);
				}
				else
				{
					conditionSet.StopChecking();
				}
			}
		}

		public void ResetConditions()
		{
			if (Application.isPlaying)
			{
				conditionSet.ResetConditions();
			}
		}

		private void OnConditionsTrue()
		{
			SetState(QuestNodeState.True);
		}

		private void OnParentStateChange(QuestNode parent)
		{
			if (parent != null && parent.GetState() == QuestNodeState.True && quest != null && quest.GetState() == QuestState.Active && GetState() == QuestNodeState.Inactive)
			{
				SetState(QuestNodeState.Active);
			}
		}

		public bool HasContent(QuestContentCategory category)
		{
			if (!IsContentValidForCurrentSpeaker(category))
			{
				return false;
			}
			QuestStateInfo stateInfo = QuestStateInfo.GetStateInfo(stateInfoList, m_state);
			if (stateInfo == null)
			{
				return false;
			}
			List<QuestContent> contentList = stateInfo.GetContentList(category);
			if (contentList != null)
			{
				return contentList.Count > 0;
			}
			return false;
		}

		public List<QuestContent> GetContentList(QuestContentCategory category)
		{
			if (!IsContentValidForCurrentSpeaker(category))
			{
				return null;
			}
			return QuestStateInfo.GetStateInfo(stateInfoList, m_state)?.GetContentList(category);
		}

		private bool IsContentValidForCurrentSpeaker(QuestContentCategory category)
		{
			if (category != QuestContentCategory.Dialogue)
			{
				return true;
			}
			if (quest == null)
			{
				return true;
			}
			if (quest.currentSpeaker == null)
			{
				if (!StringField.IsNullOrEmpty(speaker))
				{
					return object.Equals(speaker, quest.questGiverID);
				}
				return true;
			}
			return object.Equals(speaker, quest.currentSpeaker.id);
		}
	}
}
