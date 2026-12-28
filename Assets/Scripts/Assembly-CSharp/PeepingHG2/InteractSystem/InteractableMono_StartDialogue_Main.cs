using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.InteractSystem;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_StartDialogue_Main : InteractableMono
	{
		[SerializeField]
		private string _dialogueId;

		[Inject]
		private readonly DialogueService_SinglePortrait _dialogueService;

		public override void OnStartInteract(IInteractor interactor)
		{
			_dialogueService.StartDialogue(_dialogueId);
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
