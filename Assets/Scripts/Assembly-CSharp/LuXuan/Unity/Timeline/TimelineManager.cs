using System.Collections.Generic;

namespace LuXuan.Unity.Timeline
{
	public sealed class TimelineManager
	{
		private readonly Dictionary<string, ITimelineController> _timelineControllerDic = new Dictionary<string, ITimelineController>();

		public void Register(ITimelineController timelineController)
		{
			string id = timelineController.Id;
			if (_timelineControllerDic.ContainsKey(id))
			{
				PPLog.Warning("TimelineManager.Register : " + id + " 已經註冊過");
			}
			else
			{
				_timelineControllerDic.Add(id, timelineController);
			}
		}

		public void Unregister(ITimelineController timelineController)
		{
			string id = timelineController.Id;
			if (_timelineControllerDic.ContainsKey(id))
			{
				_timelineControllerDic.Remove(id);
			}
			else
			{
				PPLog.Warning("TimelineManager.Unregister : " + id + " 未註冊");
			}
		}

		public ITimelineController GetController(string id)
		{
			if (_timelineControllerDic.TryGetValue(id, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException("[TimelineManager.GetController] 找不到對應的 " + id + " TimelineController");
		}

		public ITimelineController Play(string id)
		{
			if (_timelineControllerDic.TryGetValue(id, out var value))
			{
				value.Play();
				return value;
			}
			throw new KeyNotFoundException("[TimelineManager.Play] 找不到對應的 " + id + " TimelineController");
		}

		public ITimelineController Stop(string id)
		{
			if (_timelineControllerDic.TryGetValue(id, out var value))
			{
				value.Stop();
				return value;
			}
			throw new KeyNotFoundException("[TimelineManager.Stop] 找不到對應的 " + id + " TimelineController");
		}

		public ITimelineController Pause(string id)
		{
			if (_timelineControllerDic.TryGetValue(id, out var value))
			{
				value.Pause();
				return value;
			}
			throw new KeyNotFoundException("[TimelineManager.Pause] 找不到對應的 " + id + " TimelineController");
		}

		public ITimelineController Resume(string id)
		{
			if (_timelineControllerDic.TryGetValue(id, out var value))
			{
				value.Resume();
				return value;
			}
			throw new KeyNotFoundException("[TimelineManager.Resume] 找不到對應的 " + id + " TimelineController");
		}
	}
}
