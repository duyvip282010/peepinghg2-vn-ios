using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestParticipantTextInfo
	{
		[SerializeField]
		private StringField m_id;

		[SerializeField]
		private StringField m_displayName;

		[SerializeField]
		private TextTable m_textTable;

		[SerializeField]
		private Sprite m_image;

		public StringField id => m_id;

		public StringField displayName => m_displayName;

		public Sprite image => m_image;

		public TextTable textTable => m_textTable;

		public QuestParticipantTextInfo(StringField id, StringField displayName, Sprite image, TextTable textTable)
		{
			m_id = id;
			m_displayName = displayName;
			m_image = image;
			m_textTable = textTable;
		}
	}
}
