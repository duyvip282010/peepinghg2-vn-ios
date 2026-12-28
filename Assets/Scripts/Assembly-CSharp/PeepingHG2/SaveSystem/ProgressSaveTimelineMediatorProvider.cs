using System.Collections.Generic;
using LuXuan.SaveSystem;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.SaveSystem
{
	public class ProgressSaveTimelineMediatorProvider
	{
		private readonly List<IProgressSaveTimelineMediator> _mediators = new List<IProgressSaveTimelineMediator>();

		public ProgressSaveTimelineMediatorProvider(IProgressSave progressSave, ISceneService sceneService, SceneType sceneType)
		{
			ProgressSaveTimelineMediator_Mono[] array = Object.FindObjectsByType<ProgressSaveTimelineMediator_Mono>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (ProgressSaveTimelineMediator_Mono progressSaveTimelineMediator_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(progressSaveTimelineMediator_Mono.gameObject.scene.name))
				{
					progressSaveTimelineMediator_Mono.SetProgressSave(progressSave);
					_mediators.Add(progressSaveTimelineMediator_Mono);
				}
			}
		}

		public IEnumerable<IProgressSaveTimelineMediator> GetAll()
		{
			return _mediators;
		}
	}
}
