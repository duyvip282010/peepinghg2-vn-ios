using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestContentSet
	{
		[SerializeField]
		private List<QuestContent> m_contentList = new List<QuestContent>();

		public List<QuestContent> contentList
		{
			get
			{
				return m_contentList;
			}
			set
			{
				m_contentList = value;
			}
		}

		public void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			if (contentList == null)
			{
				return;
			}
			for (int i = 0; i < contentList.Count; i++)
			{
				if (contentList[i] != null)
				{
					contentList[i].SetRuntimeReferences(quest, questNode);
				}
			}
		}

		public void DestroySubassets()
		{
			QuestSubasset.DestroyList(contentList);
		}
	}
}
