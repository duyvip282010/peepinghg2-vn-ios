using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CGTimelineMediatorProvider
	{
		private readonly List<ICGTimelineMediator> _mediators = new List<ICGTimelineMediator>();

		public CGTimelineMediatorProvider(ICGService cgService, ISceneService sceneService, SceneType sceneType)
		{
			CGTimelineMediator_Mono[] array = Object.FindObjectsByType<CGTimelineMediator_Mono>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (CGTimelineMediator_Mono cGTimelineMediator_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(cGTimelineMediator_Mono.gameObject.scene.name))
				{
					cGTimelineMediator_Mono.SetCGService(cgService);
					_mediators.Add(cGTimelineMediator_Mono);
				}
			}
		}

		public IEnumerable<ICGTimelineMediator> GetAll()
		{
			return _mediators;
		}
	}
}
