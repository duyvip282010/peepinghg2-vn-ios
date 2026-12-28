using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPWorkStateMapEventModel
	{
		private Dictionary<PPWorkState, List<string>> m_WorkStateEventDic;

		public static PPWorkStateMapEventModel Create(PPWorkStateMapEventMeta meta)
		{
			return new PPWorkStateMapEventModel(meta);
		}

		private PPWorkStateMapEventModel(PPWorkStateMapEventMeta meta)
		{
			m_WorkStateEventDic = new Dictionary<PPWorkState, List<string>>();
			if (meta == null || meta.WorkStateMapEvents == null)
			{
				return;
			}
			foreach (PPWorkStateMapEvent workStateMapEvent in meta.WorkStateMapEvents)
			{
				m_WorkStateEventDic[workStateMapEvent.WorkState] = workStateMapEvent.EventIds;
			}
		}

		public List<string> GetEventIds(PPWorkState workState)
		{
			m_WorkStateEventDic.TryGetValue(workState, out var value);
			return value;
		}
	}
}
