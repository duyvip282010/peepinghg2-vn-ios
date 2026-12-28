using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace LuXuan.Teleport.Unity
{
	public class TeleportTimelineMediatorProvider
	{
		private readonly List<ITeleportTimelineMediator> _mediators = new List<ITeleportTimelineMediator>();

		public TeleportTimelineMediatorProvider(ITeleportService teleportService, ISceneService sceneService, SceneType sceneType)
		{
			TeleportTimelineMediator_Mono[] array = Object.FindObjectsByType<TeleportTimelineMediator_Mono>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (TeleportTimelineMediator_Mono teleportTimelineMediator_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(teleportTimelineMediator_Mono.gameObject.scene.name))
				{
					teleportTimelineMediator_Mono.SetTeleportService(teleportService);
					_mediators.Add(teleportTimelineMediator_Mono);
				}
			}
		}

		public IEnumerable<ITeleportTimelineMediator> GetAll()
		{
			return _mediators;
		}
	}
}
