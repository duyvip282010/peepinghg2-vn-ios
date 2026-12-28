using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueService_AutoBubble
	{
		private readonly IDialogueControllerPool_AutoBubble _controllerPool;

		private readonly Dictionary<string, IDialogueController_AutoBubble> _currentControllerDict = new Dictionary<string, IDialogueController_AutoBubble>();

		public event Action<string, string> OnDialogueStart;

		public event Action<string, string> OnDialogueEnd;

		public event Action<string, string> OnDialogueStop;

		public DialogueService_AutoBubble(IDialogueControllerPool_AutoBubble controllerPool)
		{
			_controllerPool = controllerPool;
		}

		public void ShowDialogueUI(string controllerId, DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			GetOrCreateController(controllerId).ShowDialogueUI(uiType, checkIfHid, instant);
		}

		public void HideDialogueUI(string controllerId, bool checkIfShowed, bool instant, bool returnController, Action onFinish = null)
		{
			if (_currentControllerDict.TryGetValue(controllerId, out var value))
			{
				value.HideDialogueUI(checkIfShowed, instant, OnFinish);
			}
			void OnFinish()
			{
				onFinish?.Invoke();
				if (returnController)
				{
					ReturnController(controllerId);
				}
			}
		}

		public bool IsDialogueRunning(string controllerId)
		{
			if (_currentControllerDict.TryGetValue(controllerId, out var value))
			{
				return value.IsDialogueRunning();
			}
			return false;
		}

		public void StartDialogue(string controllerId, string dialogueId)
		{
			IDialogueController_AutoBubble orCreateController = GetOrCreateController(controllerId);
			OnDialogueStart?.Invoke(controllerId, dialogueId);
			orCreateController.StartDialogue(dialogueId, () =>
			{
				ReturnController(controllerId);
				OnDialogueEnd?.Invoke(controllerId, dialogueId);
			});
		}

		public void StopDialogue(string controllerId, string dialogueId, bool instantHideUI, Action onUiHidden = null)
		{
			if (_currentControllerDict.TryGetValue(controllerId, out var value))
			{
				value.StopDialogue(dialogueId, instantHideUI, OnUiHidden);
				OnDialogueStop?.Invoke(controllerId, dialogueId);
			}
			void OnUiHidden()
			{
				onUiHidden?.Invoke();
				ReturnController(controllerId);
			}
		}

		public void StartDialogueLine(string controllerId, DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			GetOrCreateController(controllerId).StartDialogueLine(actorId, dialogueLineParams, onFinish);
		}

		private IDialogueController_AutoBubble GetOrCreateController(string controllerId)
		{
			if (!_currentControllerDict.TryGetValue(controllerId, out var value))
			{
				value = _controllerPool.Get();
				_currentControllerDict.Add(controllerId, value);
			}
			return value;
		}

		private void ReturnController(string controllerId)
		{
			if (_currentControllerDict.TryGetValue(controllerId, out var value))
			{
				_controllerPool.Return(value);
				_currentControllerDict.Remove(controllerId);
			}
		}
	}
}
