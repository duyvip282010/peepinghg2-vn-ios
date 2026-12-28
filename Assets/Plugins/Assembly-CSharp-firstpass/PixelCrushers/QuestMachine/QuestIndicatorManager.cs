using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestIndicatorManager : MonoBehaviour, IMessageHandler
	{
		[Tooltip("Quest Indicator UI containing visual indicators for each indicator state. Can be a prefab.")]
		[SerializeField]
		private QuestIndicatorUI m_questIndicatorUI;

		[Tooltip("Show this state when the quest giver has a quest to offer.")]
		[SerializeField]
		private QuestIndicatorState m_hasQuestToOfferState = QuestIndicatorState.Offer;

		[Tooltip("Show this state when the quest giver only has quests whose offer conditions aren't met yet.")]
		[SerializeField]
		private QuestIndicatorState m_hasQuestButCannotOfferState;

		[Tooltip("Single player game. Check player's QuestJournal for active/completed quests.")]
		[SerializeField]
		private bool m_checkSinglePlayerJournal = true;

		private string m_id;

		private List<string>[] m_states;

		private Coroutine m_refreshCoroutine;

		public QuestIndicatorUI questIndicatorUI
		{
			get
			{
				return m_questIndicatorUI;
			}
			set
			{
				m_questIndicatorUI = value;
			}
		}

		public QuestIndicatorState hasQuestToOfferState
		{
			get
			{
				return m_hasQuestToOfferState;
			}
			set
			{
				m_hasQuestToOfferState = value;
			}
		}

		public QuestIndicatorState hasQuestButCannotOfferState
		{
			get
			{
				return m_hasQuestButCannotOfferState;
			}
			set
			{
				m_hasQuestButCannotOfferState = value;
			}
		}

		public bool checkSinglePlayerJournal
		{
			get
			{
				return m_checkSinglePlayerJournal;
			}
			set
			{
				m_checkSinglePlayerJournal = value;
			}
		}

		protected string myID
		{
			get
			{
				if (string.IsNullOrEmpty(m_id))
				{
					m_id = StringField.GetStringValue(QuestMachineMessages.GetID(gameObject));
				}
				return m_id;
			}
			set
			{
				m_id = value;
			}
		}

		public List<string>[] states
		{
			get
			{
				return m_states;
			}
			set
			{
				m_states = value;
			}
		}

		protected virtual void Awake()
		{
			myID = StringField.GetStringValue(QuestMachineMessages.GetID(gameObject));
			InitializeQuestIndicatorUI();
			InitializeStates();
			RegisterWithMessageSystem();
		}

		protected virtual void OnDestroy()
		{
			UnregisterWithMessageSystem();
		}

		protected virtual void Start()
		{
			Repaint();
		}

		protected virtual void OnEnable()
		{
			Repaint();
		}

		protected virtual void OnDisable()
		{
			m_refreshCoroutine = null;
		}

		protected virtual void InitializeQuestIndicatorUI()
		{
			if (questIndicatorUI == null)
			{
				questIndicatorUI = GetComponentInChildren<QuestIndicatorUI>();
			}
			if (!(questIndicatorUI == null) && questIndicatorUI.gameObject != gameObject && (!questIndicatorUI.gameObject.activeInHierarchy || questIndicatorUI.transform.parent == null))
			{
				questIndicatorUI = UnityEngine.Object.Instantiate(questIndicatorUI, transform.position, transform.rotation);
				questIndicatorUI.transform.SetParent(transform);
			}
		}

		protected virtual void RegisterWithMessageSystem()
		{
			MessageSystem.AddListener(this, "Set Indicator State", string.Empty);
			MessageSystem.AddListener(this, "Refresh Indicator", string.Empty);
			MessageSystem.AddListener(this, "Refresh UIs", string.Empty);
		}

		protected virtual void UnregisterWithMessageSystem()
		{
			MessageSystem.RemoveListener(this, "Set Indicator State", string.Empty);
			MessageSystem.RemoveListener(this, "Refresh Indicator", string.Empty);
			MessageSystem.RemoveListener(this, "Refresh UIs", string.Empty);
		}

		public virtual void OnMessage(MessageArgs messageArgs)
		{
			string targetString = messageArgs.targetString;
			if (string.IsNullOrEmpty(targetString) || string.Equals(targetString, myID) || object.Equals(QuestMachineMessages.GetID(targetString), myID))
			{
				switch (messageArgs.message)
				{
				case "Set Indicator State":
					SetIndicatorState(messageArgs.parameter, (QuestIndicatorState)messageArgs.firstValue);
					break;
				case "Refresh Indicator":
				case "Refresh UIs":
					Repaint();
					break;
				}
			}
		}

		protected virtual void InitializeStates()
		{
			int num = Enum.GetNames(typeof(QuestIndicatorState)).Length;
			states = new List<string>[num];
			for (int i = 0; i < num; i++)
			{
				states[i] = new List<string>();
			}
		}

		public virtual void SetIndicatorState(string questID, QuestIndicatorState state)
		{
			if (states == null)
			{
				InitializeStates();
			}
			for (int i = 0; i < states.Length; i++)
			{
				if (states != null && states[i].Contains(questID))
				{
					states[i].Remove(questID);
				}
			}
			states[(int)state].Add(questID);
			ShowHighestPriorityIndicator();
		}

		public virtual void Repaint()
		{
			if (enabled && gameObject.activeInHierarchy && m_refreshCoroutine == null)
			{
				m_refreshCoroutine = StartCoroutine(RefreshAtEndOfFrame());
			}
		}

		private IEnumerator RefreshAtEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			m_refreshCoroutine = null;
			RefreshFromAllQuests();
		}

		public virtual void RefreshFromAllQuests()
		{
			QuestJournal questJournal = (checkSinglePlayerJournal ? QuestMachine.GetQuestJournal() : null);
			InitializeStates();
			foreach (KeyValuePair<string, List<Quest>> allQuestInstance in QuestMachine.GetAllQuestInstances())
			{
				List<Quest> value = allQuestInstance.Value;
				if (value == null)
				{
					continue;
				}
				for (int i = 0; i < value.Count; i++)
				{
					Quest quest = value[i];
					if (!(quest == null))
					{
						QuestState state = quest.GetState();
						if (state == QuestState.Active && quest.indicatorStates != null && quest.indicatorStates.ContainsKey(myID))
						{
							QuestIndicatorState questIndicatorState = quest.indicatorStates[myID];
							states[(int)questIndicatorState].Add(StringField.GetStringValue(quest.id));
						}
						else if (state == QuestState.WaitingToStart && object.Equals(quest.questGiverID, myID) && string.IsNullOrEmpty(quest.questerID) && (!checkSinglePlayerJournal || !DoesJournalHaveQuest(questJournal, quest)))
						{
							QuestIndicatorState questIndicatorState2 = (quest.canOffer ? hasQuestToOfferState : hasQuestButCannotOfferState);
							states[(int)questIndicatorState2].Add(StringField.GetStringValue(quest.id));
						}
					}
				}
			}
			ShowHighestPriorityIndicator();
		}

		protected virtual bool DoesJournalHaveQuest(QuestJournal questJournal, Quest quest)
		{
			if (quest == null || questJournal == null)
			{
				return false;
			}
			Quest quest2 = questJournal.FindQuest(quest.id);
			if (quest2 == null)
			{
				return false;
			}
			return quest2.GetState() switch
			{
				QuestState.Successful => quest.timesAccepted < quest.maxTimes, 
				QuestState.Active => true, 
				_ => false, 
			};
		}

		public virtual void ShowHighestPriorityIndicator()
		{
			if (questIndicatorUI == null)
			{
				return;
			}
			questIndicatorUI.HideAllIndicators();
			if (states.Length == 0)
			{
				return;
			}
			for (int num = states.Length - 1; num >= 0; num--)
			{
				if (states[num].Count > 0)
				{
					questIndicatorUI.SetIndicator(num, value: true);
					break;
				}
			}
		}
	}
}
