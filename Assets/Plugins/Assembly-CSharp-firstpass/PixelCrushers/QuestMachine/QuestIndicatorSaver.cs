using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(QuestIndicatorManager))]
	public class QuestIndicatorSaver : Saver
	{
		[Serializable]
		public class QuestsData
		{
			public string[] quests;
		}

		[Serializable]
		public class Data
		{
			public QuestsData[] states;
		}

		private QuestIndicatorManager m_questIndicatorManager;

		public override void Awake()
		{
			base.Awake();
			m_questIndicatorManager = GetComponent<QuestIndicatorManager>();
		}

		public override string RecordData()
		{
			Data data = new Data();
			int num = m_questIndicatorManager.states.Length;
			data.states = new QuestsData[num];
			for (int i = 0; i < num; i++)
			{
				_ = m_questIndicatorManager.states[i].Count;
				data.states[i] = new QuestsData();
				data.states[i].quests = m_questIndicatorManager.states[i].ToArray();
			}
			return SaveSystem.Serialize(data);
		}

		public override void ApplyData(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return;
			}
			Data data = SaveSystem.Deserialize<Data>(s);
			if (data != null && data.states != null)
			{
				int num = Mathf.Max(data.states.Length, Enum.GetNames(typeof(QuestIndicatorState)).Length);
				List<string>[] array = new List<string>[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = ((i < data.states.Length) ? new List<string>(data.states[i].quests) : new List<string>());
				}
				m_questIndicatorManager.states = array;
				m_questIndicatorManager.ShowHighestPriorityIndicator();
			}
		}
	}
}
