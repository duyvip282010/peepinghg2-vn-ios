using System.Collections.Generic;

namespace LuXuan.Unity.Timeline
{
	public interface ITimelineControllerProvider
	{
		IEnumerable<ITimelineController> GetAll();
	}
}
