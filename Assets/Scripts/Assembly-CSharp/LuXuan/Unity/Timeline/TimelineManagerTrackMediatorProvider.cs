using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace LuXuan.Unity.Timeline
{
	public class TimelineManagerTrackMediatorProvider
	{
		private readonly List<ITimelineManagerTrackMediator> _mediators = new List<ITimelineManagerTrackMediator>();

		public TimelineManagerTrackMediatorProvider(TimelineManager timelineManager, ISceneService sceneService, SceneType sceneType)
		{
			TimelineManagerTrackMediator_Mono[] array = Object.FindObjectsByType<TimelineManagerTrackMediator_Mono>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (TimelineManagerTrackMediator_Mono timelineManagerTrackMediator_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(timelineManagerTrackMediator_Mono.gameObject.scene.name))
				{
					timelineManagerTrackMediator_Mono.SetTimelineManager(timelineManager);
					_mediators.Add(timelineManagerTrackMediator_Mono);
				}
			}
		}

		public IEnumerable<ITimelineManagerTrackMediator> GetAll()
		{
			return _mediators;
		}
	}
}
