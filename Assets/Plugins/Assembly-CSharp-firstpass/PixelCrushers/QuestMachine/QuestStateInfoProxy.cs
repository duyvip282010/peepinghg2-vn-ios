using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestStateInfoProxy
	{
		public QuestActionProxy[] acn;

		public QuestContentProxy[] dlg;

		public QuestContentProxy[] jrl;

		public QuestContentProxy[] hud;

		public QuestStateInfoProxy()
		{
		}

		public QuestStateInfoProxy(QuestStateInfo stateInfo)
		{
			CopyFrom(stateInfo);
		}

		public void CopyFrom(QuestStateInfo stateInfo)
		{
			if (stateInfo == null)
			{
				Debug.LogWarning("Quest Machine: QuestStateInfoProxy.CopyFrom source is null.");
				return;
			}
			acn = QuestActionProxy.NewArray(stateInfo.actionList);
			dlg = GetNewArrayForCategory(stateInfo, QuestContentCategory.Dialogue);
			jrl = GetNewArrayForCategory(stateInfo, QuestContentCategory.Journal);
			hud = GetNewArrayForCategory(stateInfo, QuestContentCategory.HUD);
		}

		private QuestContentProxy[] GetNewArrayForCategory(QuestStateInfo stateInfo, QuestContentCategory category)
		{
			if (QuestContentCategory.Dialogue > category || (int)category >= stateInfo.categorizedContentList.Count)
			{
				return new QuestContentProxy[0];
			}
			return QuestContentProxy.NewArray(stateInfo.categorizedContentList[(int)category].contentList);
		}

		public void CopyTo(QuestStateInfo stateInfo)
		{
			if (stateInfo == null)
			{
				Debug.LogWarning("Quest Machine: QuestStateInfoProxy.CopyTo destination is null.");
				return;
			}
			stateInfo.actionList = QuestActionProxy.CreateList(acn);
			stateInfo.categorizedContentList = new List<QuestContentSet>();
			for (int i = 0; i < QuestStateInfo.NumContentCategories; i++)
			{
				QuestContentSet item = QuestContentProxy.CreateContentSet(GetContentListProxy((QuestContentCategory)i));
				stateInfo.categorizedContentList.Add(item);
			}
		}

		private QuestContentProxy[] GetContentListProxy(QuestContentCategory category)
		{
			switch (category)
			{
			case QuestContentCategory.Dialogue:
				return dlg;
			case QuestContentCategory.Journal:
				return jrl;
			case QuestContentCategory.HUD:
				return hud;
			default:
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Unsupported content category '" + category.ToString() + "' when deserializing quest. Please contact the developer.");
				}
				return null;
			}
		}

		public static QuestStateInfoProxy[] NewArray(List<QuestStateInfo> stateInfoList)
		{
			if (stateInfoList == null)
			{
				Debug.LogWarning("Quest Machine: QuestStateInfoProxy.NewArray source is null.");
				return new QuestStateInfoProxy[0];
			}
			QuestStateInfoProxy[] array = new QuestStateInfoProxy[stateInfoList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestStateInfoProxy(stateInfoList[i]);
			}
			return array;
		}

		public static List<QuestStateInfo> CreateList(QuestStateInfoProxy[] stateInfoListProxy)
		{
			List<QuestStateInfo> list = new List<QuestStateInfo>();
			if (stateInfoListProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestStateInfoProxy.CreateList source is null.");
				return list;
			}
			for (int i = 0; i < stateInfoListProxy.Length; i++)
			{
				QuestStateInfo questStateInfo = new QuestStateInfo();
				stateInfoListProxy[i].CopyTo(questStateInfo);
				list.Add(questStateInfo);
			}
			return list;
		}
	}
}
