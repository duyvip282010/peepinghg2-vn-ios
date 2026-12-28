using UnityEngine;

namespace LuXuan.Unity.Timeline
{
	public class TimelineManagerTrackMediator_Mono : MonoBehaviour, ITimelineManagerTrackMediator
	{
		private TimelineManager _timelineManager;

		public void SetTimelineManager(TimelineManager timelineManager)
		{
			_timelineManager = timelineManager;
		}

		public ITimelineController GetController(string id)
		{
			return _timelineManager.GetController(id);
		}

		public ITimelineController Play(string id)
		{
			return _timelineManager.Play(id);
		}

		public ITimelineController Stop(string id)
		{
			return _timelineManager.Stop(id);
		}

		public ITimelineController Pause(string id)
		{
			return _timelineManager.Pause(id);
		}

		public ITimelineController Resume(string id)
		{
			return _timelineManager.Resume(id);
		}
	}
}
