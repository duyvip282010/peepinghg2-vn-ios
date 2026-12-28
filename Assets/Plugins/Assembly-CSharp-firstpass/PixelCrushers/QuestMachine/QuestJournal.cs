using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestJournal : IdentifiableQuestListContainer, IMessageHandler
	{
		[Tooltip("The Quest Journal UI to use. If unassigned, use the QuestMachine's default UI.")]
		[SerializeField]
		[IQuestJournalUIInspectorField]
		private Object m_questJournalUI;

		[Tooltip("The Quest HUD to use. If unassigned, use the QuestMachine's default HUD.")]
		[SerializeField]
		[IQuestHUDInspectorField]
		private Object m_questHUD;

		[Tooltip("Keep completed quests in the journal.")]
		[SerializeField]
		private bool m_rememberCompletedQuests = true;

		[Tooltip("Keep only handwritten completed quests in the journal, not procedurally generated quests.")]
		[SerializeField]
		private bool m_onlyRememberHandwrittenQuests;

		[Tooltip("When procedurally generated quests complete, pare down saved data to only success/failure content.")]
		[SerializeField]
		private bool m_compressCompletedProcgenQuests;

		[Tooltip("If tracking is enabled for a quest, disable tracking for other quests.")]
		[SerializeField]
		private bool m_onlyTrackOneQuestAtATime;

		public IQuestJournalUI questJournalUI
		{
			get
			{
				if (!(m_questJournalUI != null))
				{
					return QuestMachine.defaultQuestJournalUI;
				}
				return m_questJournalUI as IQuestJournalUI;
			}
			set
			{
				m_questJournalUI = value as Object;
			}
		}

		public IQuestHUD questHUD
		{
			get
			{
				if (!(m_questHUD != null))
				{
					return QuestMachine.defaultQuestHUD;
				}
				return m_questHUD as IQuestHUD;
			}
			set
			{
				m_questHUD = value as Object;
			}
		}

		public bool rememberCompletedQuests
		{
			get
			{
				return m_rememberCompletedQuests;
			}
			set
			{
				m_rememberCompletedQuests = value;
			}
		}

		public bool onlyRememberHandwrittenQuests
		{
			get
			{
				return m_onlyRememberHandwrittenQuests;
			}
			set
			{
				m_onlyRememberHandwrittenQuests = value;
			}
		}

		public bool compressCompletedProcgenQuests
		{
			get
			{
				return m_compressCompletedProcgenQuests;
			}
			set
			{
				m_compressCompletedProcgenQuests = value;
			}
		}

		public bool onlyTrackOneQuestAtATime
		{
			get
			{
				return m_onlyTrackOneQuestAtATime;
			}
			set
			{
				m_onlyTrackOneQuestAtATime = value;
			}
		}

		public override void Reset()
		{
			base.Reset();
			includeInSavedGameData = true;
			forwardEventsToListeners = true;
		}

		public override void Start()
		{
			base.Start();
			RepaintUIs();
		}

		public override void OnEnable()
		{
			base.OnEnable();
			if (!includeInSavedGameData)
			{
				SaveSystem.UnregisterSaver(this);
			}
			MessageSystem.AddListener(this, "Quest State Changed", string.Empty);
			MessageSystem.AddListener(this, "Quest Counter Changed", string.Empty);
			MessageSystem.AddListener(this, "Refresh UIs", string.Empty);
			MessageSystem.AddListener(this, "Quest Track Toggle Changed", string.Empty);
		}

		public override void OnDisable()
		{
			base.OnDisable();
			MessageSystem.RemoveListener(this);
		}

		public override void OnMessage(MessageArgs messageArgs)
		{
			base.OnMessage(messageArgs);
			Quest quest = ((messageArgs.sender != null) ? (messageArgs.sender as Quest) : null);
			if (quest != null && quest != FindQuest(quest.id))
			{
				return;
			}
			switch (messageArgs.message)
			{
			case "Quest State Changed":
				CheckQuestState(messageArgs);
				RepaintUIs();
				break;
			case "Quest Counter Changed":
			case "Refresh UIs":
				RepaintUIs();
				break;
			case "Quest Track Toggle Changed":
				if (!CheckTrackingToggles(messageArgs.parameter))
				{
					RepaintUIs();
				}
				break;
			}
		}

		protected virtual void CheckQuestState(MessageArgs messageArgs)
		{
			if (messageArgs.firstValue != null || messageArgs.values.Length < 2 || messageArgs.values[1] == null || !(messageArgs.values[1].GetType() == typeof(QuestState)))
			{
				return;
			}
			Quest quest = FindQuest(messageArgs.parameter);
			if (quest == null)
			{
				return;
			}
			QuestState questState = (QuestState)messageArgs.values[1];
			if (questState == QuestState.Successful || questState == QuestState.Failed)
			{
				if (quest.deleteWhenComplete || !rememberCompletedQuests || (onlyRememberHandwrittenQuests && quest.isProcedurallyGenerated))
				{
					DeleteQuest(FindQuest(messageArgs.parameter));
				}
				else if (quest.isProcedurallyGenerated)
				{
					quest.CompressGeneratedContent();
				}
			}
		}

		public virtual void ShowJournalUI()
		{
			if (questJournalUI != null)
			{
				questJournalUI.Show(this);
			}
		}

		public virtual void HideJournalUI()
		{
			if (questJournalUI != null)
			{
				questJournalUI.Hide();
			}
		}

		public virtual void ToggleJournalUI()
		{
			if (questJournalUI != null)
			{
				questJournalUI.Toggle(this);
			}
		}

		public virtual bool CheckTrackingToggles(string questID)
		{
			if (!onlyTrackOneQuestAtATime)
			{
				return false;
			}
			Quest quest = FindQuest(questID);
			if (quest == null || !quest.showInTrackHUD)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < questList.Count; i++)
			{
				if (!(questList[i] == null) && questList[i].showInTrackHUD && !object.Equals(questList[i].id, questID))
				{
					questList[i].showInTrackHUD = false;
					flag = true;
				}
			}
			if (flag)
			{
				QuestMachineMessages.RefreshUIs(quest);
			}
			return flag;
		}

		public virtual void AbandonQuest(Quest quest)
		{
			if (!(quest == null) && quest.isAbandonable)
			{
				if (quest.rememberIfAbandoned)
				{
					quest.SetState(QuestState.Abandoned);
				}
				else
				{
					quest.ExecuteStateActions(QuestState.Abandoned);
					DeleteQuest(quest.id);
				}
				QuestMachineMessages.QuestAbandoned(this, quest.id);
				if (questJournalUI != null && questJournalUI.isVisible)
				{
					questJournalUI.SelectQuest(null);
				}
				RepaintUIs();
			}
		}

		public override Quest AddQuest(Quest quest)
		{
			if (quest == null)
			{
				return null;
			}
			Quest result = base.AddQuest(quest);
			CheckTrackingToggles(StringField.GetStringValue(quest.id));
			return result;
		}

		public override void ApplyData(string data)
		{
			base.ApplyData(data);
			VerifyTrueNodeChildrenAreActive();
			RepaintUIs();
		}

		protected virtual void VerifyTrueNodeChildrenAreActive()
		{
			foreach (Quest quest in questList)
			{
				if (quest.GetState() != QuestState.Active)
				{
					continue;
				}
				HashSet<QuestNode> hashSet = new HashSet<QuestNode>();
				foreach (QuestNode node in quest.nodeList)
				{
					if (hashSet.Contains(node))
					{
						continue;
					}
					hashSet.Add(node);
					if (node.GetState() != QuestNodeState.True)
					{
						continue;
					}
					foreach (QuestNode child in node.childList)
					{
						if (child.GetState() == QuestNodeState.Inactive)
						{
							child.SetState(QuestNodeState.Active);
						}
					}
				}
			}
		}

		public virtual void RepaintUIs()
		{
			if (questJournalUI != null)
			{
				questJournalUI.Repaint(this);
			}
			if (questHUD != null)
			{
				questHUD.Repaint(this);
			}
		}
	}
}
