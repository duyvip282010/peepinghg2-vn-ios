using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIQuestHUD : UnityUIBaseUI, IQuestHUD
	{
		[SerializeField]
		private RectTransform m_contentContainer;

		[Header("UI Templates")]
		[SerializeField]
		private UnityUITextTemplate m_questGroupTemplate;

		[SerializeField]
		private UnityUITextTemplate m_activeQuestHeadingTemplate;

		[SerializeField]
		private UnityUITextTemplate m_activeQuestBodyTemplate;

		[SerializeField]
		private UnityUITextTemplate m_completedQuestHeadingTemplate;

		[SerializeField]
		private UnityUITextTemplate m_completedQuestBodyTemplate;

		[SerializeField]
		private UnityUIIconListTemplate m_iconListTemplate;

		[SerializeField]
		private UnityUIButtonListTemplate m_buttonListTemplate;

		[SerializeField]
		private UnityUITextTemplate[] m_subheadingTemplates;

		[Header("Visibility")]
		[SerializeField]
		private bool m_showHUD = true;

		[SerializeField]
		[Tooltip("Organize quests by group.")]
		private bool m_useGroups;

		[SerializeField]
		private bool m_showActiveQuests = true;

		[SerializeField]
		private bool m_showSuccessfulQuests;

		[SerializeField]
		private bool m_showFailedQuests;

		[Tooltip("If no quests are being tracked, hide HUD.")]
		[SerializeField]
		private bool m_hideIfNoTrackedQuests;

		protected List<string> expandedGroupNames = new List<string>();

		protected CanvasGroup m_canvasGroup;

		private Coroutine m_refreshCoroutine;

		public RectTransform contentContainer
		{
			get
			{
				return m_contentContainer;
			}
			set
			{
				m_contentContainer = value;
			}
		}

		public UnityUITextTemplate questGroupTemplate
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

		public UnityUITextTemplate activeQuestHeadingTemplate
		{
			get
			{
				return m_activeQuestHeadingTemplate;
			}
			set
			{
				m_activeQuestHeadingTemplate = value;
			}
		}

		public UnityUITextTemplate activeQuestBodyTemplate
		{
			get
			{
				return m_activeQuestBodyTemplate;
			}
			set
			{
				m_activeQuestBodyTemplate = value;
			}
		}

		public UnityUITextTemplate completedQuestHeadingTemplate
		{
			get
			{
				return m_completedQuestHeadingTemplate;
			}
			set
			{
				m_completedQuestHeadingTemplate = value;
			}
		}

		public UnityUITextTemplate completedQuestBodyTemplate
		{
			get
			{
				return m_completedQuestBodyTemplate;
			}
			set
			{
				m_completedQuestBodyTemplate = value;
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

		public bool showHUD
		{
			get
			{
				return m_showHUD;
			}
			set
			{
				m_showHUD = value;
			}
		}

		public bool useGroups
		{
			get
			{
				return m_useGroups;
			}
			set
			{
				m_useGroups = value;
			}
		}

		public bool showActiveQuests
		{
			get
			{
				return m_showActiveQuests;
			}
			set
			{
				m_showActiveQuests = value;
			}
		}

		public bool showSuccessfulQuests
		{
			get
			{
				return m_showSuccessfulQuests;
			}
			set
			{
				m_showSuccessfulQuests = value;
			}
		}

		public bool showFailedQuests
		{
			get
			{
				return m_showFailedQuests;
			}
			set
			{
				m_showFailedQuests = value;
			}
		}

		public bool hideIfNoTrackedQuests
		{
			get
			{
				return m_hideIfNoTrackedQuests;
			}
			set
			{
				m_hideIfNoTrackedQuests = value;
			}
		}

		protected bool isQuestActive { get; set; }

		protected UnityUIInstancedContentManager contentManager { get; set; }

		protected override RectTransform currentContentContainer => contentContainer;

		protected override UnityUIInstancedContentManager currentContentManager => contentManager;

		protected override UnityUITextTemplate currentHeadingTemplate
		{
			get
			{
				if (!isQuestActive)
				{
					return completedQuestHeadingTemplate;
				}
				return activeQuestHeadingTemplate;
			}
		}

		protected override UnityUITextTemplate[] currentSubheadingTemplates => subheadingTemplates;

		protected override UnityUITextTemplate currentBodyTemplate
		{
			get
			{
				if (!isQuestActive)
				{
					return completedQuestBodyTemplate;
				}
				return activeQuestBodyTemplate;
			}
		}

		protected override UnityUIIconListTemplate currentIconListTemplate => iconListTemplate;

		protected override UnityUIButtonListTemplate currentButtonListTemplate => buttonListTemplate;

		protected QuestListContainer questListContainer { get; set; }

		protected override void Awake()
		{
			base.Awake();
			contentManager = new UnityUIInstancedContentManager();
			if (contentContainer == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Content Container is unassigned.", this);
			}
			if (questGroupTemplate != null)
			{
				questGroupTemplate.gameObject.SetActive(value: false);
			}
			if (activeQuestHeadingTemplate != null)
			{
				activeQuestHeadingTemplate.gameObject.SetActive(value: false);
			}
			if (activeQuestBodyTemplate != null)
			{
				activeQuestBodyTemplate.gameObject.SetActive(value: false);
			}
			if (completedQuestHeadingTemplate != null)
			{
				completedQuestHeadingTemplate.gameObject.SetActive(value: false);
			}
			if (completedQuestBodyTemplate != null)
			{
				completedQuestBodyTemplate.gameObject.SetActive(value: false);
			}
		}

		protected virtual void OnDisable()
		{
			m_refreshCoroutine = null;
		}

		public virtual void SetVisibility(QuestListContainer questListContainer, bool value)
		{
			showHUD = value;
			if ((isVisible && !showHUD) || (!isVisible && showHUD))
			{
				Toggle(questListContainer);
			}
		}

		public virtual void Show(QuestListContainer questListContainer)
		{
			showHUD = true;
			if (ShouldBeVisible())
			{
				Show();
				Repaint(questListContainer);
			}
		}

		public override void Hide()
		{
			showHUD = false;
			base.Hide();
		}

		public virtual void Toggle(QuestListContainer questListContainer)
		{
			if (isVisible)
			{
				Hide();
			}
			else
			{
				Show(questListContainer);
			}
		}

		public virtual void Repaint(QuestListContainer questListContainer)
		{
			this.questListContainer = questListContainer;
			if (ShouldBeVisible())
			{
				if (uiPanel != null)
				{
					uiPanel.Open();
				}
				if (m_refreshCoroutine == null)
				{
					m_refreshCoroutine = StartCoroutine(RefreshAtEndOfFrame());
				}
			}
			else
			{
				MakeInvisible();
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
			MakeVisible();
			currentContentManager.RetireInstances();
			if (useGroups && questGroupTemplate != null)
			{
				RefreshByGroup();
			}
			else
			{
				AddQuestsToContent(null, showAll: true, showUngrouped: false);
			}
			currentContentManager.DespawnRetiredInstances();
		}

		protected virtual void RefreshByGroup()
		{
			List<StringField> list = new List<StringField>();
			foreach (Quest quest in questListContainer.questList)
			{
				if (!(quest == null) && !StringField.IsNullOrEmpty(quest.group) && !list.Contains(quest.group))
				{
					QuestState state = quest.GetState();
					if (quest.showInTrackHUD && ((state == QuestState.Active && showActiveQuests) || (state == QuestState.Successful && showSuccessfulQuests) || (state == QuestState.Failed && showFailedQuests)))
					{
						list.Add(quest.group);
					}
				}
			}
			SortGroupNames(list);
			foreach (StringField item in list)
			{
				string stringValue = StringField.GetStringValue(item);
				UnityUITextTemplate instance = currentContentManager.AcquireTextInstance(questGroupTemplate, stringValue);
				currentContentManager.Add(instance, currentContentContainer);
				AddQuestsToContent(item, showAll: false, showUngrouped: false);
			}
			AddQuestsToContent(null, showAll: false, showUngrouped: true);
		}

		protected virtual void SortGroupNames(List<StringField> groups)
		{
			groups.Sort((StringField x, StringField y) => string.Compare(StringField.GetStringValue(x), StringField.GetStringValue(y)));
		}

		protected virtual void AddQuestsToContent(StringField group, bool showAll, bool showUngrouped)
		{
			foreach (Quest quest in questListContainer.questList)
			{
				if (quest == null || (!showAll && (!showUngrouped || !StringField.IsNullOrEmpty(quest.group)) && !(StringField.GetStringValue(quest.group) == StringField.GetStringValue(group))))
				{
					continue;
				}
				QuestState state = quest.GetState();
				if (!quest.showInTrackHUD || ((state != QuestState.Active || !showActiveQuests) && (state != QuestState.Successful || !showSuccessfulQuests) && (state != QuestState.Failed || !showFailedQuests)))
				{
					continue;
				}
				QuestStateInfo stateInfo = quest.GetStateInfo(state);
				List<QuestContent> list = new List<QuestContent>();
				list.AddRange(stateInfo.GetContentList(QuestContentCategory.HUD));
				isQuestActive = quest.GetState() == QuestState.Active;
				AddContents(list);
				for (int i = 0; i < quest.nodeList.Count; i++)
				{
					list.Clear();
					List<QuestContent> contentList = quest.nodeList[i].GetContentList(QuestContentCategory.HUD);
					if (contentList != null)
					{
						list.AddRange(contentList);
					}
					isQuestActive = quest.nodeList[i].GetState() == QuestNodeState.Active;
					AddContents(list);
				}
			}
		}

		private UnityUITextTemplate GetQuestNameTemplateForState(QuestState state)
		{
			if (state != QuestState.Active)
			{
				return completedQuestHeadingTemplate;
			}
			return activeQuestHeadingTemplate;
		}

		public virtual bool IsGroupExpanded(string groupName)
		{
			return expandedGroupNames.Contains(groupName);
		}

		public virtual void ToggleGroup(string groupName)
		{
			if (IsGroupExpanded(groupName))
			{
				expandedGroupNames.Remove(groupName);
			}
			else
			{
				expandedGroupNames.Add(groupName);
			}
		}

		protected virtual bool ShouldBeVisible()
		{
			if (!showHUD)
			{
				return false;
			}
			if (questListContainer == null)
			{
				return false;
			}
			if (!hideIfNoTrackedQuests)
			{
				return true;
			}
			foreach (Quest quest in questListContainer.questList)
			{
				if (!(quest == null))
				{
					QuestState state = quest.GetState();
					if (quest.showInTrackHUD && ((state == QuestState.Active && showActiveQuests) || (state == QuestState.Successful && showSuccessfulQuests) || (state == QuestState.Failed && showFailedQuests)))
					{
						return true;
					}
				}
			}
			return false;
		}

		protected virtual void MakeInvisible()
		{
			if (m_canvasGroup == null)
			{
				m_canvasGroup = GetComponent<CanvasGroup>();
				if (m_canvasGroup == null)
				{
					m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
				}
			}
			m_canvasGroup.alpha = 0f;
			if (m_refreshCoroutine != null)
			{
				StopCoroutine(m_refreshCoroutine);
				m_refreshCoroutine = null;
			}
		}

		protected virtual void MakeVisible()
		{
			if (!(m_canvasGroup == null))
			{
				m_canvasGroup.alpha = 1f;
			}
		}
	}
}
