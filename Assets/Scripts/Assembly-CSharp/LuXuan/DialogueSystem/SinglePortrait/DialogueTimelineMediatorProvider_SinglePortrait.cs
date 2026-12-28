using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialogueTimelineMediatorProvider_SinglePortrait : IDialogueTimelineMediatorProvider
	{
		private readonly List<IDialogueTimelineMediator> _mediators = new List<IDialogueTimelineMediator>();

		public DialogueTimelineMediatorProvider_SinglePortrait(DialogueService_SinglePortrait dialogueService, ISceneService sceneService, SceneType sceneType)
		{
			DialogueTimelineMediatorMono_SinglePortrait[] array = Object.FindObjectsByType<DialogueTimelineMediatorMono_SinglePortrait>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (DialogueTimelineMediatorMono_SinglePortrait dialogueTimelineMediatorMono_SinglePortrait in array)
			{
				if (sceneType == sceneService.GetSceneType(dialogueTimelineMediatorMono_SinglePortrait.gameObject.scene.name))
				{
					dialogueTimelineMediatorMono_SinglePortrait.SetDialogueService(dialogueService);
					_mediators.Add(dialogueTimelineMediatorMono_SinglePortrait);
				}
			}
		}

		public IEnumerable<IDialogueTimelineMediator> GetAll()
		{
			return _mediators;
		}
	}
}
