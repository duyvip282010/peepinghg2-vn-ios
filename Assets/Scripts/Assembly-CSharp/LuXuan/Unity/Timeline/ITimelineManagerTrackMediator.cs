namespace LuXuan.Unity.Timeline
{
	public interface ITimelineManagerTrackMediator
	{
		void SetTimelineManager(TimelineManager timelineManager);

		ITimelineController GetController(string id);

		ITimelineController Play(string id);

		ITimelineController Stop(string id);

		ITimelineController Pause(string id);

		ITimelineController Resume(string id);
	}
}
