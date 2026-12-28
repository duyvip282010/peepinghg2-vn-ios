using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIQuestAlertUI : UnityUIBaseUI, IQuestAlertUI
	{
		protected struct QueuedContent
		{
			public string questID;

			public List<QuestContent> contents;

			public string message;

			public QueuedContent(string questID, List<QuestContent> contents)
			{
				this.questID = questID;
				this.contents = contents;
				message = null;
			}

			public QueuedContent(string message)
			{
				this.message = message;
				questID = null;
				contents = null;
			}
		}

		[SerializeField]
		private RectTransform m_contentContainer;

		[Header("UI Templates")]
		[SerializeField]
		private UnityUIContainerTemplate m_alertContainerTemplate;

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

		[Tooltip("Use container template even for single-element content such as a single string.")]
		[SerializeField]
		private bool m_alwaysUseContainerTemplate;

		[Header("Duration")]
		[Tooltip("Queue new alerts if an alert is currently showing. If your alert UI scrolls alerts, you probably want this to be UNticked.")]
		[SerializeField]
		private bool m_queueAlerts;

		[Tooltip("Minimum duration in seconds to show alerts.")]
		[SerializeField]
		private float m_minDisplayDuration = 5f;

		[Tooltip("Duration to show alerts in characters per second.")]
		[SerializeField]
		private int m_charsPerSecDuration = 50;

		[Tooltip("When hiding after last content is done, leave last content visible during hide animation.")]
		[SerializeField]
		private bool m_leaveLastContentVisibleDuringHide;

		[SerializeField]
		private UnityEvent m_onShowAlert = new UnityEvent();

		protected Coroutine timedDespawnCoroutine;

		protected Queue<QueuedContent> queuedAlerts = new Queue<QueuedContent>();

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

		public UnityUIContainerTemplate alertContainerTemplate
		{
			get
			{
				return m_alertContainerTemplate;
			}
			set
			{
				m_alertContainerTemplate = value;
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

		public bool alwaysUseContainerTemplate
		{
			get
			{
				return m_alwaysUseContainerTemplate;
			}
			set
			{
				m_alwaysUseContainerTemplate = value;
			}
		}

		public bool queueAlerts
		{
			get
			{
				return m_queueAlerts;
			}
			set
			{
				m_queueAlerts = value;
			}
		}

		public float minDisplayDuration
		{
			get
			{
				return m_minDisplayDuration;
			}
			set
			{
				m_minDisplayDuration = value;
			}
		}

		public int charsPerSecDuration
		{
			get
			{
				return m_charsPerSecDuration;
			}
			set
			{
				m_charsPerSecDuration = value;
			}
		}

		public bool leaveLastContentVisibleDuringHide
		{
			get
			{
				return m_leaveLastContentVisibleDuringHide;
			}
			set
			{
				m_leaveLastContentVisibleDuringHide = value;
			}
		}

		public UnityEvent onShowAlert => m_onShowAlert;

		protected UnityUIInstancedContentManager contentManager { get; set; }

		protected override RectTransform currentContentContainer => contentContainer;

		protected override UnityUIInstancedContentManager currentContentManager
		{
			get
			{
				if (contentManager == null)
				{
					contentManager = new UnityUIInstancedContentManager();
				}
				return contentManager;
			}
		}

		protected override UnityUITextTemplate currentHeadingTemplate => headingTemplate;

		protected override UnityUITextTemplate[] currentSubheadingTemplates => subheadingTemplates;

		protected override UnityUITextTemplate currentBodyTemplate => bodyTemplate;

		protected override UnityUIIconListTemplate currentIconListTemplate => iconListTemplate;

		protected override UnityUIButtonListTemplate currentButtonListTemplate => buttonListTemplate;

		protected override void Awake()
		{
			base.Awake();
			contentManager = new UnityUIInstancedContentManager();
			if (alertContainerTemplate != null)
			{
				alertContainerTemplate.gameObject.SetActive(value: false);
			}
			if (contentContainer == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Content Container is unassigned.", this);
			}
			if (alertContainerTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Alert Container Template is unassigned.", this);
			}
		}

		public override void Show()
		{
			currentContentManager.Clear();
			base.Show();
		}

		public virtual void ShowAlert(string questID, List<QuestContent> contents)
		{
			if (contents == null || contents.Count == 0)
			{
				return;
			}
			if (!isVisible)
			{
				Show();
			}
			if (queueAlerts && timedDespawnCoroutine != null)
			{
				queuedAlerts.Enqueue(new QueuedContent(questID, contents));
				return;
			}
			UnityUIContentTemplate unityUIContentTemplate;
			if (contents.Count == 1 && !alwaysUseContainerTemplate)
			{
				AddContent(contents[0]);
				unityUIContentTemplate = ((contentManager.instancedContent.Count == 0) ? null : contentManager.instancedContent[contentManager.instancedContent.Count - 1]);
			}
			else
			{
				UnityUIContainerTemplate unityUIContainerTemplate = Object.Instantiate(alertContainerTemplate);
				unityUIContentTemplate = unityUIContainerTemplate;
				contentManager.Add(unityUIContainerTemplate, currentContentContainer);
				UnityUIInstancedContentManager unityUIInstancedContentManager = contentManager;
				contentManager = new UnityUIInstancedContentManager();
				for (int i = 0; i < contents.Count; i++)
				{
					AddContent(contents[i]);
					unityUIContainerTemplate.AddInstanceToContainer(contentManager.GetLastAdded());
				}
				contentManager = unityUIInstancedContentManager;
			}
			if (unityUIContentTemplate != null)
			{
				timedDespawnCoroutine = StartCoroutine(TimedDespawn(unityUIContentTemplate, GetDisplayDuration(contents)));
			}
			onShowAlert.Invoke();
		}

		protected override void AddContent(QuestContent content)
		{
			base.AddContent(content);
		}

		public virtual void ShowAlert(string message)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}
			if (!isVisible)
			{
				Show();
			}
			if (queueAlerts && timedDespawnCoroutine != null)
			{
				Debug.Log("queue " + message);
				queuedAlerts.Enqueue(new QueuedContent(message));
			}
			else if (alwaysUseContainerTemplate)
			{
				UnityUIContainerTemplate unityUIContainerTemplate = Object.Instantiate(alertContainerTemplate);
				UnityUIContainerTemplate unityUIContainerTemplate2 = unityUIContainerTemplate;
				contentManager.Add(unityUIContainerTemplate, currentContentContainer);
				UnityUIInstancedContentManager unityUIInstancedContentManager = contentManager;
				contentManager = new UnityUIInstancedContentManager();
				AddBodyContent(message);
				unityUIContainerTemplate.AddInstanceToContainer(contentManager.GetLastAdded());
				contentManager = unityUIInstancedContentManager;
				if (unityUIContainerTemplate2 != null)
				{
					timedDespawnCoroutine = StartCoroutine(TimedDespawn(unityUIContainerTemplate2, GetDisplayDuration(message)));
				}
				onShowAlert.Invoke();
			}
			else
			{
				UnityUITextTemplate unityUITextTemplate = Object.Instantiate(bodyTemplate);
				currentContentManager.Add(unityUITextTemplate, currentContentContainer);
				unityUITextTemplate.Assign(message);
				timedDespawnCoroutine = StartCoroutine(TimedDespawn(unityUITextTemplate, GetDisplayDuration(message)));
				onShowAlert.Invoke();
			}
		}

		public void ShowAlert(StringField stringField)
		{
			ShowAlert(StringField.GetStringValue(stringField));
		}

		protected virtual IEnumerator TimedDespawn(UnityUIContentTemplate instance, float duration)
		{
			if (instance != null)
			{
				yield return new WaitForSeconds(duration);
				if (leaveLastContentVisibleDuringHide && contentManager.instancedContent.Count <= 1 && queuedAlerts.Count == 0)
				{
					Hide();
				}
				else
				{
					contentManager.Remove(instance);
					if (contentManager.instancedContent.Count == 0 && queuedAlerts.Count == 0)
					{
						Hide();
					}
				}
			}
			timedDespawnCoroutine = null;
			if (queuedAlerts.Count > 0)
			{
				QueuedContent queuedContent = queuedAlerts.Dequeue();
				if (string.IsNullOrEmpty(queuedContent.message))
				{
					ShowAlert(queuedContent.questID, queuedContent.contents);
				}
				else
				{
					ShowAlert(queuedContent.message);
				}
			}
		}

		protected float GetDisplayDuration(List<QuestContent> contents)
		{
			float num = minDisplayDuration;
			if (contents != null)
			{
				for (int i = 0; i < contents.Count; i++)
				{
					num = Mathf.Max(num, GetDisplayDuration(contents[i]));
				}
			}
			return num;
		}

		protected float GetDisplayDuration(QuestContent content)
		{
			if (content is HeadingTextQuestContent)
			{
				return GetDisplayDuration((content as HeadingTextQuestContent).headingText);
			}
			if (content is BodyTextQuestContent)
			{
				return GetDisplayDuration((content as BodyTextQuestContent).bodyText);
			}
			if (content is IconQuestContent)
			{
				return GetDisplayDuration((content as IconQuestContent).caption);
			}
			return minDisplayDuration;
		}

		protected float GetDisplayDuration(StringField stringField)
		{
			return GetDisplayDuration(StringField.GetStringValue(stringField));
		}

		protected virtual float GetDisplayDuration(string text)
		{
			return Mathf.Max(minDisplayDuration, string.IsNullOrEmpty(text) ? 0f : ((float)text.Length / (float)charsPerSecDuration));
		}
	}
}
