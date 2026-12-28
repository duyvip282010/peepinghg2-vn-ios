using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class BasicUIContent
	{
		[SerializeField]
		private Sprite m_icon;

		[SerializeField]
		private StringField m_headingText;

		[SerializeField]
		private StringField m_bodyText;

		private List<QuestContent> m_contentList;

		public Sprite icon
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

		public StringField headingText
		{
			get
			{
				return m_headingText;
			}
			set
			{
				m_headingText = value;
			}
		}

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

		public List<QuestContent> contentList
		{
			get
			{
				if (m_contentList == null)
				{
					m_contentList = CreateContentList();
				}
				return m_contentList;
			}
		}

		private List<QuestContent> CreateContentList()
		{
			List<QuestContent> list = new List<QuestContent>();
			if (icon != null)
			{
				IconQuestContent iconQuestContent = ScriptableObjectUtility.CreateScriptableObject<IconQuestContent>();
				iconQuestContent.name = "Icon";
				iconQuestContent.image = icon;
				iconQuestContent.color = Color.white;
				list.Add(iconQuestContent);
			}
			if (!StringField.IsNullOrEmpty(m_headingText))
			{
				HeadingTextQuestContent headingTextQuestContent = ScriptableObjectUtility.CreateScriptableObject<HeadingTextQuestContent>();
				headingTextQuestContent.name = "Heading";
				headingTextQuestContent.headingLevel = 1;
				headingTextQuestContent.headingText = headingText;
				list.Add(headingTextQuestContent);
			}
			if (!StringField.IsNullOrEmpty(bodyText))
			{
				BodyTextQuestContent bodyTextQuestContent = ScriptableObjectUtility.CreateScriptableObject<BodyTextQuestContent>();
				bodyTextQuestContent.name = "Body";
				bodyTextQuestContent.bodyText = bodyText;
				list.Add(bodyTextQuestContent);
			}
			return list;
		}

		public void DestroyContentList()
		{
			if (m_contentList != null)
			{
				for (int i = 0; i < m_contentList.Count; i++)
				{
					QuestContent questContent = m_contentList[i];
					if (!(questContent == null))
					{
						UnityEngine.Object.Destroy(questContent);
					}
				}
			}
			m_contentList = null;
		}
	}
}
