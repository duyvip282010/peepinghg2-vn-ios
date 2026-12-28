using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Unity.Timeline
{
	public class TimelineControllerProvider_Mono : MonoBehaviour, ITimelineControllerProvider
	{
		[SerializeField]
		private TimelineController[] _timelineControllers;

		public IEnumerable<ITimelineController> GetAll()
		{
			return _timelineControllers;
		}
	}
}
