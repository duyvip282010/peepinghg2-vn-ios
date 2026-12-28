using System;
using System.Collections.Generic;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestActionProxyContainer
	{
		public QuestActionProxy[] actions;

		public QuestActionProxyContainer()
		{
		}

		public QuestActionProxyContainer(List<QuestAction> actionList)
		{
			int num = actionList?.Count ?? 0;
			QuestActionProxy[] array = new QuestActionProxy[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new QuestActionProxy(actionList[i]);
			}
		}

		public static List<QuestAction> CreateList(QuestActionProxyContainer proxy)
		{
			if (proxy == null || proxy.actions == null)
			{
				return new List<QuestAction>();
			}
			return QuestActionProxy.CreateList(proxy.actions);
		}
	}
}
