using System;
using System.Collections.Generic;

namespace LuXuan.Unity.Timeline
{
	public class TimelinePresenter : IDisposable
	{
		private readonly TimelineManager _timelineManager;

		private readonly IEnumerable<ITimelineController> _timelineControllers;

		public TimelinePresenter(TimelineManager timelineManager, ITimelineControllerProvider timelineControllerProvider)
		{
			_timelineManager = timelineManager;
			_timelineControllers = timelineControllerProvider.GetAll();
			foreach (ITimelineController timelineController in _timelineControllers)
			{
				_timelineManager.Register(timelineController);
			}
		}

		public void Dispose()
		{
			foreach (ITimelineController timelineController in _timelineControllers)
			{
				_timelineManager.Unregister(timelineController);
			}
		}
	}
}
