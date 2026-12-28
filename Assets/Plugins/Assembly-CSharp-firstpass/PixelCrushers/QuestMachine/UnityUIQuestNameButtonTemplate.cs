using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIQuestNameButtonTemplate : UnityUIContentTemplate
	{
		[SerializeField]
		private Image m_icon;

		[SerializeField]
		private UnityUIButtonTemplate m_buttonTemplate;

		[SerializeField]
		private UnityUIToggleTemplate m_trackToggleTemplate;

		public Image icon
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

		public UnityUIButtonTemplate buttonTemplate
		{
			get
			{
				return m_buttonTemplate;
			}
			set
			{
				m_buttonTemplate = value;
			}
		}

		public UnityUIToggleTemplate trackToggleTemplate
		{
			get
			{
				return m_trackToggleTemplate;
			}
			set
			{
				m_trackToggleTemplate = value;
			}
		}

		public virtual void Awake()
		{
			if (buttonTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: UI Button Template is unassigned.", this);
			}
			if (trackToggleTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: UI Track Toggle Template is unassigned.", this);
			}
		}

		public virtual void Assign(Quest quest, ToggleChangedDelegate trackToggleDelegate)
		{
			if (!(quest == null))
			{
				buttonTemplate.Assign(quest.icon, 1, StringField.GetStringValue(quest.title));
				bool isVisible = quest.GetState() == QuestState.Active && quest.isTrackable;
				trackToggleTemplate.Assign(isVisible, quest.showInTrackHUD, quest, trackToggleDelegate);
				if (icon != null)
				{
					icon.gameObject.SetActive(quest.icon != null);
					icon.sprite = quest.icon;
				}
			}
		}
	}
}
