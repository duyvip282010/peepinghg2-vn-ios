using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ActionStateText
	{
		[SerializeField]
		private StringField m_dialogueText;

		[SerializeField]
		private StringField m_journalText;

		[SerializeField]
		private StringField m_hudText;

		[SerializeField]
		private StringField m_alertText;

		public StringField dialogueText
		{
			get
			{
				return m_dialogueText;
			}
			set
			{
				m_dialogueText = value;
			}
		}

		public StringField journalText
		{
			get
			{
				return m_journalText;
			}
			set
			{
				m_journalText = value;
			}
		}

		public StringField hudText
		{
			get
			{
				return m_hudText;
			}
			set
			{
				m_hudText = value;
			}
		}

		public StringField alertText
		{
			get
			{
				return m_alertText;
			}
			set
			{
				m_alertText = value;
			}
		}
	}
}
