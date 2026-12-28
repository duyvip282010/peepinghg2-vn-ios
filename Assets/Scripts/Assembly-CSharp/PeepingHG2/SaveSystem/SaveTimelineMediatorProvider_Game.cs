using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.SaveSystem
{
	public class SaveTimelineMediatorProvider_Game
	{
		private readonly List<ISaveTimelineMediator_Game> _mediators = new List<ISaveTimelineMediator_Game>();

		public SaveTimelineMediatorProvider_Game(SaveService_Game gameSave, ISceneService sceneService, SceneType sceneType)
		{
			SaveTimelineMediatorMono_Game[] array = Object.FindObjectsByType<SaveTimelineMediatorMono_Game>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (SaveTimelineMediatorMono_Game saveTimelineMediatorMono_Game in array)
			{
				if (sceneType == sceneService.GetSceneType(saveTimelineMediatorMono_Game.gameObject.scene.name))
				{
					saveTimelineMediatorMono_Game.SetSaveService(gameSave);
					_mediators.Add(saveTimelineMediatorMono_Game);
				}
			}
		}

		public IEnumerable<ISaveTimelineMediator_Game> GetAll()
		{
			return _mediators;
		}
	}
}
