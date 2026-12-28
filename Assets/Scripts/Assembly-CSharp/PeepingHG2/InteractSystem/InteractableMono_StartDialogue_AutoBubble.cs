using LuXuan.InteractSystem;
using PeepingHG2.DialogueSystem;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_StartDialogue_AutoBubble : InteractableMono
	{
		[SerializeField]
		private string _dialogueControllerId;

		[SerializeField]
		private string _dialogueId;

		[Inject]
		private readonly DialogueService_AutoBubble _dialogueService;

		public override void OnStartInteract(IInteractor interactor)
		{
			_dialogueService.StartDialogue(_dialogueControllerId, _dialogueId);
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}
	}
}
