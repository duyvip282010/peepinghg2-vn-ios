using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class BodyTextQuestContent : QuestContent
	{
		[Tooltip("Text to show in regular body text style.")]
		[StringFieldTextArea(true)]
		[SerializeField]
		private StringField m_bodyText;

		public StringField bodyText
		{
			get
			{
				return m_bodyText;
			}
			set
			{
				m_bodyText = value;
			}
		}

		public override StringField originalText
		{
			get
			{
				return bodyText;
			}
			set
			{
				bodyText = value;
			}
		}

		public override string GetEditorName()
		{
			if (!(bodyText == null))
			{
				return "Text: " + bodyText;
			}
			return "Body Text";
		}

		public override void SetDefaultTextTable(TextTable textTable)
		{
			if (m_bodyText == null)
			{
				m_bodyText = new StringField();
			}
			m_bodyText.SetDefaultTextTable(textTable);
		}
	}
}
