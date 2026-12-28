using LuXuan.DialogueSystem.SinglePortrait;
using NodeCanvas.DialogueTrees;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionBehaviour_StartDialogue_Main : CharacterInteractionBehaviour
	{
		[Header("要播放的對話，可以不填 dialogueId")]
		[SerializeField]
		private DialogueTree _dialogueTree;

		[SerializeField]
		private string _dialogueId;

		[Inject]
		private readonly DialogueService_SinglePortrait _dialogueService;

		public override void HandlePointerClick(PointerEventData eventData)
		{
			HandleInteract();
		}

		public override void HandleInteract()
		{
			string dialogueId = (string.IsNullOrEmpty(_dialogueId) ? _dialogueTree.name : _dialogueId);
			_dialogueService.StartDialogue(dialogueId);
		}
	}
}
