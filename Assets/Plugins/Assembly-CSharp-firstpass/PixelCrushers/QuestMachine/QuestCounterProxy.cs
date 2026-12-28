using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestCounterProxy
	{
		public string name;

		public int val;

		public int min;

		public int max;

		public bool rand;

		public QuestCounterUpdateMode mode;

		public QuestCounterMessageEventProxy[] messages;

		public QuestCounterProxy()
		{
		}

		public QuestCounterProxy(QuestCounter counter)
		{
			CopyFrom(counter);
		}

		public void CopyFrom(QuestCounter counter)
		{
			if (counter == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterProxy.CopyFrom source is null.");
				return;
			}
			name = StringField.GetStringValue(counter.name);
			val = counter.currentValue;
			min = counter.minValue;
			max = counter.maxValue;
			rand = counter.randomizeInitialValue;
			mode = counter.updateMode;
			messages = QuestCounterMessageEventProxy.NewArray(counter.messageEventList);
		}

		public void CopyTo(QuestCounter counter)
		{
			if (counter == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterProxy.CopyTo destination is null.");
				return;
			}
			counter.name = new StringField(name);
			counter.SetValue(val, QuestCounterSetValueMode.DontInformListeners);
			counter.minValue = min;
			counter.maxValue = max;
			counter.randomizeInitialValue = rand;
			counter.updateMode = mode;
			counter.messageEventList = QuestCounterMessageEventProxy.CreateList(messages);
		}

		public static QuestCounterProxy[] NewArray(List<QuestCounter> counters)
		{
			if (counters == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterProxy.NewArray source is null.");
				return new QuestCounterProxy[0];
			}
			QuestCounterProxy[] array = new QuestCounterProxy[counters.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestCounterProxy(counters[i]);
			}
			return array;
		}

		public static List<QuestCounter> CreateList(QuestCounterProxy[] countersProxy)
		{
			List<QuestCounter> list = new List<QuestCounter>();
			if (countersProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterProxy.CreateList source is null.");
				return list;
			}
			for (int i = 0; i < countersProxy.Length; i++)
			{
				QuestCounter questCounter = new QuestCounter();
				countersProxy[i].CopyTo(questCounter);
				list.Add(questCounter);
			}
			return list;
		}
	}
}
