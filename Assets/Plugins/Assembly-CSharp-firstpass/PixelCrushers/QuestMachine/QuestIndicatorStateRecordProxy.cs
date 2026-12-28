using System;
using System.Collections.Generic;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestIndicatorStateRecordProxy
	{
		public string id;

		public QuestIndicatorState indicator;

		public QuestIndicatorStateRecordProxy(string id, QuestIndicatorState indicator)
		{
			this.id = id;
			this.indicator = indicator;
		}

		public static QuestIndicatorStateRecordProxy[] NewArray(Dictionary<string, QuestIndicatorState> indicatorRecords)
		{
			if (indicatorRecords == null)
			{
				return null;
			}
			QuestIndicatorStateRecordProxy[] array = new QuestIndicatorStateRecordProxy[indicatorRecords.Count];
			int num = 0;
			foreach (KeyValuePair<string, QuestIndicatorState> indicatorRecord in indicatorRecords)
			{
				array[num] = new QuestIndicatorStateRecordProxy(indicatorRecord.Key, indicatorRecord.Value);
				num++;
			}
			return array;
		}

		public static Dictionary<string, QuestIndicatorState> ArrayToDictionary(QuestIndicatorStateRecordProxy[] array)
		{
			Dictionary<string, QuestIndicatorState> dictionary = new Dictionary<string, QuestIndicatorState>();
			if (array == null)
			{
				return dictionary;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					dictionary.Add(array[i].id, array[i].indicator);
				}
			}
			return dictionary;
		}
	}
}
