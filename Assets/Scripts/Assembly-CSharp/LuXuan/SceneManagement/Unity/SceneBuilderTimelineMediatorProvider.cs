using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.SceneManagement.Unity
{
	public class SceneBuilderTimelineMediatorProvider
	{
		private readonly List<ISceneBuilderTimelineMediator> _mediators = new List<ISceneBuilderTimelineMediator>();

		public SceneBuilderTimelineMediatorProvider(ISceneBuilder sceneBuilder, ISceneService sceneService, SceneType sceneType)
		{
			SceneBuilderTimelineMediator_Mono[] array = Object.FindObjectsByType<SceneBuilderTimelineMediator_Mono>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (SceneBuilderTimelineMediator_Mono sceneBuilderTimelineMediator_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(sceneBuilderTimelineMediator_Mono.gameObject.scene.name))
				{
					sceneBuilderTimelineMediator_Mono.SetSceneBuilder(sceneBuilder);
					_mediators.Add(sceneBuilderTimelineMediator_Mono);
				}
			}
		}

		public IEnumerable<ISceneBuilderTimelineMediator> GetAll()
		{
			return _mediators;
		}
	}
}
