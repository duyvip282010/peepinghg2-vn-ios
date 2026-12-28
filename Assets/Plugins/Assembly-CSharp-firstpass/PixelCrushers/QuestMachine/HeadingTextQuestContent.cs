using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class HeadingTextQuestContent : QuestContent
	{
		[Tooltip("Use the quest's Title for the heading text.")]
		[SerializeField]
		private bool m_useQuestTitle;

		[Tooltip("Text to show in heading text style.")]
		[SerializeField]
		private StringField m_headingText;

		[Tooltip("Heading level (1=main heading, 2=subheading, etc.)")]
		[Range(1f, 5f)]
		[SerializeField]
		private int m_headingLevel = 1;

		private static StringField UnassignedQuestNameField = new StringField("Quest");

		public bool useQuestTitle
		{
			get
			{
				return m_useQuestTitle;
			}
			set
			{
				m_useQuestTitle = value;
			}
		}

		public int headingLevel
		{
			get
			{
				return m_headingLevel;
			}
			set
			{
				m_headingLevel = value;
			}
		}

		public StringField headingText
		{
			get
			{
				if (!m_useQuestTitle)
				{
					return m_headingText;
				}
				if (!(quest != null))
				{
					return UnassignedQuestNameField;
				}
				return quest.title;
			}
			set
			{
				m_headingText = value;
			}
		}

		public override StringField originalText
		{
			get
			{
				return headingText;
			}
			set
			{
				headingText = value;
			}
		}

		public override string GetEditorName()
		{
			if (!useQuestTitle)
			{
				return "Heading: " + headingText;
			}
			return "Heading: <Quest Title>";
		}

		public override void SetDefaultTextTable(TextTable textTable)
		{
			if (m_headingText == null)
			{
				m_headingText = new StringField();
			}
			m_headingText.SetDefaultTextTable(textTable);
		}
	}
}
