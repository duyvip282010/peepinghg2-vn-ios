using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestActionProxy
	{
		public string t;

		public string s;

		public QuestActionProxy()
		{
		}

		public QuestActionProxy(QuestAction action)
		{
			CopyFrom(action);
		}

		public void CopyFrom(QuestAction action)
		{
			if (action == null)
			{
				Debug.LogWarning("Quest Machine: QuestActionProxy.CopyFrom source is null.");
				return;
			}
			t = action.GetType().FullName;
			action.OnBeforeProxySerialization();
			s = JsonUtility.ToJson(action);
		}

		public static QuestActionProxy[] NewArray(List<QuestAction> actionList)
		{
			if (actionList == null)
			{
				Debug.LogWarning("Quest Machine: QuestActionProxy.NewArray source is null.");
				return new QuestActionProxy[0];
			}
			QuestActionProxy[] array = new QuestActionProxy[actionList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestActionProxy(actionList[i]);
			}
			return array;
		}

		public static List<QuestAction> CreateList(QuestActionProxy[] actionListProxy)
		{
			List<QuestAction> list = new List<QuestAction>();
			if (actionListProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestActionProxy.CreateList source is null.");
				return list;
			}
			foreach (QuestActionProxy questActionProxy in actionListProxy)
			{
				if (questActionProxy != null && !string.IsNullOrEmpty(questActionProxy.t) && !string.IsNullOrEmpty(questActionProxy.s))
				{
					Type typeFromName = RuntimeTypeUtility.GetTypeFromName(questActionProxy.t);
					QuestAction questAction = ScriptableObject.CreateInstance(RuntimeTypeUtility.GetWrapperType(typeFromName) ?? typeFromName) as QuestAction;
					if (questAction != null)
					{
						JsonUtility.FromJsonOverwrite(questActionProxy.s, questAction);
						questAction.OnAfterProxyDeserialization();
						list.Add(questAction);
					}
				}
			}
			return list;
		}
	}
}
