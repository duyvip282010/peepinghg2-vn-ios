using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	public abstract class UnityUIBaseUI : MonoBehaviour
	{
		[Header("UI Elements")]
		[SerializeField]
		private RectTransform m_mainPanel;

		[SerializeField]
		private UITextField m_entityName;

		[SerializeField]
		private Image m_entityImage;

		public bool isVisible
		{
			get
			{
				if (!(uiPanel != null))
				{
					if (!(mainPanel != null))
					{
						return false;
					}
					return mainPanel.gameObject.activeInHierarchy;
				}
				return uiPanel.isOpen;
			}
		}

		public RectTransform mainPanel
		{
			get
			{
				return m_mainPanel;
			}
			set
			{
				m_mainPanel = value;
			}
		}

		public UITextField entityName
		{
			get
			{
				return m_entityName;
			}
			set
			{
				m_entityName = value;
			}
		}

		public Image entityImage
		{
			get
			{
				return m_entityImage;
			}
			set
			{
				m_entityImage = value;
			}
		}

		protected UIPanel uiPanel { get; set; }

		protected UnityUIIconListTemplate currentIconList { get; set; }

		protected UnityUIButtonListTemplate currentButtonList { get; set; }

		protected abstract RectTransform currentContentContainer { get; }

		protected abstract UnityUIInstancedContentManager currentContentManager { get; }

		protected abstract UnityUITextTemplate currentHeadingTemplate { get; }

		protected abstract UnityUITextTemplate[] currentSubheadingTemplates { get; }

		protected abstract UnityUITextTemplate currentBodyTemplate { get; }

		protected abstract UnityUIIconListTemplate currentIconListTemplate { get; }

		protected abstract UnityUIButtonListTemplate currentButtonListTemplate { get; }

		protected virtual void Awake()
		{
			uiPanel = GetComponent<UIPanel>();
			currentIconList = null;
			currentButtonList = null;
			InitializeTemplates();
		}

		protected virtual void InitializeTemplates()
		{
			if (currentHeadingTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Heading Template is unassigned.", this);
			}
			if (currentBodyTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Body Template is unassigned.", this);
			}
			if (currentIconListTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Icon List Template is unassigned.", this);
			}
			if (currentIconListTemplate != null && currentIconListTemplate.iconTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Icon List Template's Icon Template is unassigned.", this);
			}
			if (currentButtonListTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Button List Template is unassigned.", this);
			}
			if (currentButtonListTemplate != null && currentButtonListTemplate.buttonTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Button List Template's Button Template is unassigned.", this);
			}
			if (currentHeadingTemplate != null)
			{
				currentHeadingTemplate.gameObject.SetActive(value: false);
			}
			if (currentBodyTemplate != null)
			{
				currentBodyTemplate.gameObject.SetActive(value: false);
			}
			if (currentIconListTemplate != null)
			{
				currentIconListTemplate.gameObject.SetActive(value: false);
			}
			if (currentButtonListTemplate != null)
			{
				currentButtonListTemplate.gameObject.SetActive(value: false);
			}
			if (currentSubheadingTemplates == null)
			{
				return;
			}
			for (int i = 0; i < currentSubheadingTemplates.Length; i++)
			{
				if (currentSubheadingTemplates[i] != null)
				{
					currentSubheadingTemplates[i].gameObject.SetActive(value: false);
				}
			}
		}

		public void RefreshNavigableSelectables()
		{
			if (uiPanel != null)
			{
				uiPanel.RefreshAfterOneFrame();
			}
		}

		public virtual void Show()
		{
			if (uiPanel == null)
			{
				uiPanel = GetComponent<UIPanel>();
			}
			if (uiPanel != null && !uiPanel.isOpen)
			{
				uiPanel.Open();
			}
			mainPanel.gameObject.SetActive(value: true);
		}

		public virtual void Hide()
		{
			if (uiPanel != null)
			{
				uiPanel.Close();
			}
			else
			{
				mainPanel.gameObject.SetActive(value: false);
			}
		}

		protected virtual UnityUITextTemplate GetHeadingTemplate(int level)
		{
			if (level <= 1)
			{
				return currentHeadingTemplate;
			}
			int num = level - 2;
			if (currentSubheadingTemplates != null && num < currentSubheadingTemplates.Length && currentSubheadingTemplates[num] != null)
			{
				return currentSubheadingTemplates[num];
			}
			if (Debug.isDebugBuild)
			{
				Debug.LogWarning("Quest Machine: Quest content wants to use heading level " + level + " but no template is defined for it in the UI. Using the main heading template.", this);
			}
			return currentHeadingTemplate;
		}

		protected virtual void SetContents(QuestParticipantTextInfo speaker, List<QuestContent> contents)
		{
			string displayName = ((speaker != null) ? StringField.GetStringValue(speaker.displayName) : null);
			Sprite image = speaker?.image;
			SetContents(displayName, image, contents);
		}

		protected virtual void SetContents(string displayName, Sprite image, List<QuestContent> contents)
		{
			if (entityName != null)
			{
				entityName.text = displayName;
			}
			if (entityImage != null)
			{
				entityImage.sprite = image;
			}
			if (currentContentContainer == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Current content container is unassigned; not adding UI content.", this);
				}
			}
			else
			{
				currentContentManager.Clear();
				currentIconList = null;
				currentButtonList = null;
				AddContents(contents);
				RefreshNavigableSelectables();
			}
		}

		protected virtual void AddContents(List<QuestContent> contents)
		{
			if (contents != null)
			{
				for (int i = 0; i < contents.Count; i++)
				{
					AddContent(contents[i]);
				}
			}
		}

		protected virtual void AddContent(QuestContent content)
		{
			if (!(content == null))
			{
				if (content is HeadingTextQuestContent)
				{
					AddHeadingContent(content as HeadingTextQuestContent);
				}
				else if (content is BodyTextQuestContent)
				{
					AddBodyContent(content as BodyTextQuestContent);
				}
				else if (content is ButtonQuestContent)
				{
					AddButtonContent(content as ButtonQuestContent);
				}
				else if (content is IconQuestContent)
				{
					AddIconContent(content as IconQuestContent);
				}
				else if (content is AudioClipQuestContent)
				{
					AddAudioContent(content as AudioClipQuestContent);
				}
				else
				{
					AddGenericContent(content);
				}
			}
		}

		protected virtual void AddHeadingContent(HeadingTextQuestContent headingContent)
		{
			string runtimeText = headingContent.runtimeText;
			UnityUITextTemplate instance = currentContentManager.AcquireTextInstance(GetHeadingTemplate(headingContent.headingLevel), runtimeText);
			currentContentManager.Add(instance, currentContentContainer);
			currentIconList = null;
		}

		protected virtual void AddBodyContent(BodyTextQuestContent bodyContent)
		{
			string runtimeText = bodyContent.runtimeText;
			UnityUITextTemplate instance = currentContentManager.AcquireTextInstance(currentBodyTemplate, runtimeText);
			currentContentManager.Add(instance, currentContentContainer);
			currentIconList = null;
		}

		protected virtual void AddBodyContent(string bodyContentString)
		{
			UnityUITextTemplate unityUITextTemplate = currentContentManager.AcquireTextInstance(currentBodyTemplate, bodyContentString);
			currentContentManager.Add(unityUITextTemplate, currentContentContainer);
			unityUITextTemplate.Assign(bodyContentString);
			currentIconList = null;
		}

		protected virtual void AddIconContent(IconQuestContent iconContent)
		{
			PrepareIconList();
			currentIconList.AddIcon(iconContent);
		}

		protected virtual void PrepareIconList()
		{
			if (currentIconList == null)
			{
				currentIconList = AddIconList();
			}
		}

		protected virtual UnityUIIconListTemplate AddIconList()
		{
			UnityUIIconListTemplate unityUIIconListTemplate = Object.Instantiate(currentIconListTemplate);
			currentContentManager.Add(unityUIIconListTemplate, currentContentContainer);
			return unityUIIconListTemplate;
		}

		protected virtual void AddButtonContent(ButtonQuestContent buttonContent)
		{
			PrepareButtonList();
			currentButtonList.AddButton(buttonContent);
		}

		protected virtual void PrepareButtonList()
		{
			if (currentButtonList == null)
			{
				currentButtonList = AddButtonList();
			}
		}

		protected virtual UnityUIButtonListTemplate AddButtonList()
		{
			UnityUIButtonListTemplate unityUIButtonListTemplate = Object.Instantiate(currentButtonListTemplate);
			currentContentManager.Add(unityUIButtonListTemplate, currentContentContainer);
			return unityUIButtonListTemplate;
		}

		protected virtual void AddAudioContent(AudioClipQuestContent audioContent)
		{
			if (!(audioContent == null) && !(audioContent.audioClip == null) && audioContent.useAudioSourceOn != null)
			{
				audioContent.useAudioSourceOn.PlayOneShot(audioContent.audioClip);
			}
		}

		protected virtual void AddGenericContent(QuestContent content)
		{
			if (!(content == null))
			{
				string runtimeText = content.runtimeText;
				if (!string.IsNullOrEmpty(runtimeText))
				{
					AddBodyContent(runtimeText);
				}
			}
		}

		protected virtual void ClearContent()
		{
			currentContentManager.Clear();
		}
	}
}
