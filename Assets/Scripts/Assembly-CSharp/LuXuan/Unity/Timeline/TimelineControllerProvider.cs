using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace LuXuan.Unity.Timeline
{
	public class TimelineControllerProvider : ITimelineControllerProvider
	{
		private readonly List<ITimelineController> _mediators = new List<ITimelineController>();

		public TimelineControllerProvider(ISceneService sceneService, SceneType sceneType)
		{
			TimelineController[] array = Object.FindObjectsByType<TimelineController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (TimelineController timelineController in array)
			{
				if (sceneType == sceneService.GetSceneType(timelineController.gameObject.scene.name))
				{
					_mediators.Add(timelineController);
				}
			}
		}

		public IEnumerable<ITimelineController> GetAll()
		{
			return _mediators;
		}
	}
}
