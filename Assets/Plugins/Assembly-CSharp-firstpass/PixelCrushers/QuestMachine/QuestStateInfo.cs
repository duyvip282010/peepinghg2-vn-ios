using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestStateInfo
	{
		[Tooltip("Run these actions when this state becomes active.")]
		[SerializeField]
		private List<QuestAction> m_actionList = new List<QuestAction>();

		[Tooltip("Content for each UI category (dialogue, journal, HUD).")]
		[SerializeField]
		private List<QuestContentSet> m_categorizedContentList = new List<QuestContentSet>();

		public static int NumContentCategories = Enum.GetNames(typeof(QuestContentCategory)).Length - 3;

		public List<QuestAction> actionList
		{
			get
			{
				return m_actionList;
			}
			set
			{
				m_actionList = value;
			}
		}

		public List<QuestContentSet> categorizedContentList
		{
			get
			{
				return m_categorizedContentList;
			}
			set
			{
				m_categorizedContentList = value;
			}
		}

		public QuestStateInfo()
		{
			if (categorizedContentList.Count < NumContentCategories)
			{
				for (int i = categorizedContentList.Count; i < NumContentCategories; i++)
				{
					categorizedContentList.Add(new QuestContentSet());
				}
			}
		}

		public void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			if (actionList != null)
			{
				for (int i = 0; i < actionList.Count; i++)
				{
					if (actionList[i] != null)
					{
						actionList[i].SetRuntimeReferences(quest, questNode);
					}
				}
			}
			if (categorizedContentList == null)
			{
				return;
			}
			for (int j = 0; j < categorizedContentList.Count; j++)
			{
				if (categorizedContentList[j] != null)
				{
					categorizedContentList[j].SetRuntimeReferences(quest, questNode);
				}
			}
		}

		public bool HasContent(QuestContentCategory category)
		{
			List<QuestContent> contentList = GetContentList(category);
			if (contentList != null)
			{
				return contentList.Count > 0;
			}
			return false;
		}

		public List<QuestContent> GetContentList(QuestContentCategory category)
		{
			if (categorizedContentList == null || (int)category >= categorizedContentList.Count)
			{
				return null;
			}
			return m_categorizedContentList[(int)category].contentList;
		}

		public void CloneSubassetsInto(QuestStateInfo copy, Quest quest = null)
		{
			if (copy == null || copy.categorizedContentList == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassetsInto() failed because the destination copy or its content list is null.");
				}
				return;
			}
			if (m_actionList == null || m_categorizedContentList == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassetsInto() failed because the original state info's action list or content list is null.");
				}
				return;
			}
			if (copy.categorizedContentList.Count != m_categorizedContentList.Count)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassetsInto() failed because the destination copy's content list is a different size than the original's.");
				}
				return;
			}
			copy.actionList = QuestSubasset.CloneList(m_actionList, quest);
			for (int i = 0; i < m_categorizedContentList.Count; i++)
			{
				if (copy.categorizedContentList[i] == null)
				{
					copy.categorizedContentList[i] = new QuestContentSet();
				}
				copy.categorizedContentList[i].contentList = QuestSubasset.CloneList(m_categorizedContentList[i].contentList, quest);
			}
		}

		public void DestroySubassets()
		{
			QuestSubasset.DestroyList(actionList);
			if (categorizedContentList != null)
			{
				for (int i = 0; i < categorizedContentList.Count; i++)
				{
					categorizedContentList[i].DestroySubassets();
				}
			}
		}

		public static int GetNumQuestStates()
		{
			return Enum.GetNames(typeof(QuestState)).Length;
		}

		public static int GetNumQuestNodeStates()
		{
			return Enum.GetNames(typeof(QuestNodeState)).Length;
		}

		public static QuestStateInfo GetStateInfo(List<QuestStateInfo> stateInfoList, QuestState questState)
		{
			ValidateStateInfoListCount(stateInfoList, GetNumQuestStates());
			return stateInfoList[(int)questState];
		}

		public static QuestStateInfo GetStateInfo(List<QuestStateInfo> stateInfoList, QuestNodeState questNodeState)
		{
			ValidateStateInfoListCount(stateInfoList, GetNumQuestNodeStates());
			return stateInfoList[(int)questNodeState];
		}

		public static void ValidateStateInfoListCount(List<QuestStateInfo> stateInfoList, int numStates = -1)
		{
			if (numStates == -1)
			{
				numStates = GetNumQuestNodeStates();
			}
			if (stateInfoList.Count < numStates)
			{
				for (int i = stateInfoList.Count; i < numStates; i++)
				{
					stateInfoList.Add(new QuestStateInfo());
				}
			}
		}

		public static void ValidateCategorizedContentListCount(List<QuestContentSet> categorizedContentList, int numStates = -1)
		{
			if (numStates == -1)
			{
				numStates = 3;
			}
			if (categorizedContentList.Count < numStates)
			{
				for (int i = categorizedContentList.Count; i < numStates; i++)
				{
					categorizedContentList.Add(new QuestContentSet());
				}
			}
		}

		public static void CloneSubassets(List<QuestStateInfo> original, List<QuestStateInfo> copy, Quest quest = null)
		{
			if (original == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassets() failed because original is null.");
				}
			}
			else if (copy == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassets() failed because copy is null.");
				}
			}
			else if (copy.Count != original.Count)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestStateInfo.CloneSubassets() failed because original and copy are different sizes.");
				}
			}
			else
			{
				for (int i = 0; i < original.Count; i++)
				{
					original[i].CloneSubassetsInto(copy[i], quest);
				}
			}
		}

		public static void DestroyListSubassets(List<QuestStateInfo> list)
		{
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i].DestroySubassets();
				}
			}
		}
	}
}
