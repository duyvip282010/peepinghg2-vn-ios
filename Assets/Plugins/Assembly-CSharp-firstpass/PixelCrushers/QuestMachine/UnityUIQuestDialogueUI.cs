using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIQuestDialogueUI : UnityUIBaseUI, IQuestDialogueUI, IMessageHandler
	{
		[SerializeField]
		private Button m_cancelButton;

		[SerializeField]
		private Button m_closeButton;

		[SerializeField]
		private Button m_backButton;

		[SerializeField]
		private Button m_acceptButton;

		[SerializeField]
		private Button m_declineButton;

		[SerializeField]
		private RectTransform m_contentContainer;

		[Header("UI Templates")]
		[SerializeField]
		private UnityUITextTemplate m_headingTemplate;

		[SerializeField]
		private UnityUITextTemplate[] m_subheadingTemplates;

		[SerializeField]
		private UnityUITextTemplate m_bodyTemplate;

		[SerializeField]
		private UnityUIIconListTemplate m_iconListTemplate;

		[SerializeField]
		private UnityUIButtonListTemplate m_buttonListTemplate;

		public Button cancelButton
		{
			get
			{
				return m_cancelButton;
			}
			set
			{
				m_cancelButton = value;
			}
		}

		public Button closeButton
		{
			get
			{
				return m_closeButton;
			}
			set
			{
				m_closeButton = value;
			}
		}

		public Button backButton
		{
			get
			{
				return m_backButton;
			}
			set
			{
				m_backButton = value;
			}
		}

		public Button acceptButton
		{
			get
			{
				return m_acceptButton;
			}
			set
			{
				m_acceptButton = value;
			}
		}

		public Button declineButton
		{
			get
			{
				return m_declineButton;
			}
			set
			{
				m_declineButton = value;
			}
		}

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

		public UnityUITextTemplate headingTemplate
		{
			get
			{
				return m_headingTemplate;
			}
			set
			{
				m_headingTemplate = value;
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

		public UnityUITextTemplate bodyTemplate
		{
			get
			{
				return m_bodyTemplate;
			}
			set
			{
				m_bodyTemplate = value;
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

		protected UnityUIInstancedContentManager contentManager { get; set; }

		protected override RectTransform currentContentContainer => contentContainer;

		protected override UnityUIInstancedContentManager currentContentManager => contentManager;

		protected override UnityUITextTemplate currentHeadingTemplate => headingTemplate;

		protected override UnityUITextTemplate[] currentSubheadingTemplates => subheadingTemplates;

		protected override UnityUITextTemplate currentBodyTemplate => bodyTemplate;

		protected override UnityUIIconListTemplate currentIconListTemplate => iconListTemplate;

		protected override UnityUIButtonListTemplate currentButtonListTemplate => buttonListTemplate;

		protected UIScrollbarEnabler scrollbarEnabler { get; set; }

		protected Quest selectedQuest { get; set; }

		protected QuestParameterDelegate acceptHandler { get; set; }

		protected QuestParameterDelegate declineHandler { get; set; }

		protected QuestParameterDelegate backHandler { get; set; }

		protected Coroutine selectCoroutine { get; set; }

		protected override void Awake()
		{
			base.Awake();
			contentManager = new UnityUIInstancedContentManager();
			if (contentContainer == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Content Container is unassigned.", this);
			}
			scrollbarEnabler = GetComponentInChildren<UIScrollbarEnabler>();
		}

		protected virtual void OnEnable()
		{
			MessageSystem.AddListener(this, "Group Button Clicked", string.Empty);
		}

		protected virtual void OnDisable()
		{
			MessageSystem.RemoveListener(this);
		}

		public virtual void ShowContents(QuestParticipantTextInfo speaker, List<QuestContent> contents)
		{
			Show();
			mainPanel.gameObject.SetActive(value: true);
			SetContents(speaker, contents);
			SetControlButtons(enableClose: true, enableBack: false, enableAcceptDecline: false);
			if (scrollbarEnabler != null)
			{
				scrollbarEnabler.CheckScrollbarWithResetValue(1f);
			}
		}

		protected virtual bool ContainsGroupButton(List<QuestContent> contents)
		{
			if (contents == null)
			{
				return false;
			}
			for (int i = 0; i < contents.Count; i++)
			{
				ButtonQuestContent buttonQuestContent = contents[i] as ButtonQuestContent;
				if (buttonQuestContent != null && buttonQuestContent.groupNumber != -1)
				{
					return true;
				}
			}
			return false;
		}

		protected virtual void SetControlButtons(bool enableClose, bool enableBack, bool enableAcceptDecline)
		{
			SetControlButtonsInteractable(value: true);
			closeButton.gameObject.SetActive(enableClose);
			backButton.gameObject.SetActive(enableBack);
			acceptButton.gameObject.SetActive(enableAcceptDecline);
			declineButton.gameObject.SetActive(enableAcceptDecline);
			if (InputDeviceManager.autoFocus)
			{
				Button selectable;
				if (enableAcceptDecline)
				{
					selectable = declineButton;
				}
				else
				{
					selectable = (enableBack ? backButton : closeButton);
				}
				if (selectCoroutine != null)
				{
					StopCoroutine(selectCoroutine);
				}
				selectCoroutine = StartCoroutine(SelectAfterOneFrame(selectable));
			}
			RefreshNavigableSelectables();
		}

		protected virtual void SetControlButtonsInteractable(bool value)
		{
			if (cancelButton != null)
			{
				cancelButton.interactable = value;
			}
			closeButton.interactable = value;
			backButton.interactable = value;
			acceptButton.interactable = value;
			declineButton.interactable = value;
		}

		protected IEnumerator SelectAfterOneFrame(Selectable selectable)
		{
			yield return null;
			if (selectable != null)
			{
				selectable.Select();
			}
			selectCoroutine = null;
		}

		public virtual void ShowOfferConditionsUnmet(QuestParticipantTextInfo speaker, List<QuestContent> contents, List<Quest> quests)
		{
			foreach (Quest quest in quests)
			{
				if (quest.offerConditionsUnmetContentList != null && quest.offerConditionsUnmetContentList.Count > 0)
				{
					ShowContents(speaker, quest.offerConditionsUnmetContentList);
					return;
				}
			}
			ShowContents(speaker, contents);
		}

		public virtual void ShowOfferQuest(QuestParticipantTextInfo speaker, Quest quest, QuestParameterDelegate acceptHandler, QuestParameterDelegate declineHandler)
		{
			selectedQuest = quest;
			this.acceptHandler = acceptHandler;
			this.declineHandler = declineHandler;
			ShowContents(speaker, quest.offerContentList);
			SetControlButtons(enableClose: false, enableBack: false, enableAcceptDecline: true);
		}

		public void AcceptQuest()
		{
			acceptHandler(selectedQuest);
		}

		public void DeclineQuest()
		{
			declineHandler(selectedQuest);
		}

		public void Back()
		{
			backHandler(selectedQuest);
		}

		public void SetBackHandler(QuestParameterDelegate backHandler)
		{
			this.backHandler = backHandler;
			backButton.gameObject.SetActive(backHandler != null);
		}

		public virtual void ShowActiveQuest(QuestParticipantTextInfo speaker, Quest quest, QuestParameterDelegate continueHandler, QuestParameterDelegate backHandler)
		{
			selectedQuest = quest;
			this.backHandler = backHandler;
			List<QuestContent> contentList = quest.GetContentList(QuestContentCategory.Dialogue, speaker);
			ShowContents(speaker, contentList);
			SetControlButtons(enableClose: true, backHandler != null, enableAcceptDecline: false);
			if (ContainsGroupButton(contentList))
			{
				SetControlButtonsInteractable(value: false);
			}
		}

		public virtual void ShowCompletedQuest(QuestParticipantTextInfo speaker, List<Quest> quests)
		{
			if (quests == null || quests.Count == 0)
			{
				return;
			}
			foreach (Quest quest in quests)
			{
				if (quest == null)
				{
					continue;
				}
				List<QuestContent> contentList = quest.GetContentList(QuestContentCategory.Dialogue);
				if (contentList.Count != 0)
				{
					ShowContents(speaker, contentList);
					SetControlButtons(enableClose: true, enableBack: false, enableAcceptDecline: false);
					if (ContainsGroupButton(contentList))
					{
						SetControlButtonsInteractable(value: false);
					}
				}
			}
		}

		public virtual void ShowQuestList(QuestParticipantTextInfo speaker, List<QuestContent> activeQuestsContents, List<Quest> activeQuests, List<QuestContent> offerableQuestsContents, List<Quest> offerableQuests, QuestParameterDelegate selectHandler)
		{
			ShowContents(speaker, null);
			SetControlButtons(enableClose: true, enableBack: false, enableAcceptDecline: false);
			if (activeQuests != null && activeQuests.Count > 0)
			{
				currentButtonList = null;
				AddQuestList(activeQuestsContents, activeQuests, selectHandler);
			}
			if (offerableQuests != null && offerableQuests.Count > 0)
			{
				currentButtonList = null;
				AddQuestList(offerableQuestsContents, offerableQuests, selectHandler);
			}
		}

		public void AddQuestList(List<QuestContent> contents, List<Quest> quests, QuestParameterDelegate selectHandler)
		{
			AddContents(contents);
			if (quests == null)
			{
				return;
			}
			for (int i = 0; i < quests.Count; i++)
			{
				Quest quest = quests[i];
				if (quest == null)
				{
					continue;
				}
				PrepareButtonList();
				if (selectHandler != null)
				{
					currentButtonList.AddButton(quest.icon, 1, StringField.GetStringValue(quest.title), () =>
					{
						selectHandler(quest);
					});
				}
				else
				{
					currentButtonList.AddButton(quest.icon, 1, StringField.GetStringValue(quest.title), null);
				}
			}
		}

		public void OnMessage(MessageArgs messageArgs)
		{
			if (!string.Equals(messageArgs.message, "Group Button Clicked"))
			{
				return;
			}
			SetControlButtonsInteractable(value: true);
			int intValue = messageArgs.intValue;
			for (int i = 0; i < contentManager.instancedContent.Count; i++)
			{
				UnityUIButtonListTemplate unityUIButtonListTemplate = contentManager.instancedContent[i] as UnityUIButtonListTemplate;
				if (!(unityUIButtonListTemplate != null) || unityUIButtonListTemplate.instances == null)
				{
					continue;
				}
				for (int j = 0; j < unityUIButtonListTemplate.instances.Count; j++)
				{
					UnityUIButtonTemplate unityUIButtonTemplate = unityUIButtonListTemplate.instances[j] as UnityUIButtonTemplate;
					if (unityUIButtonTemplate != null && unityUIButtonTemplate.groupNumber == intValue && unityUIButtonTemplate.button != null)
					{
						unityUIButtonTemplate.button.interactable = false;
					}
				}
			}
		}
	}
}
