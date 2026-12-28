using LuXuan.SceneManagement;
using PeepingHG2.CG;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionBehaviour_PlayCG : CharacterInteractionBehaviour
	{
		[SerializeField]
		private CGMode _cgMode;

		[SerializeField]
		private string _cgId;

		[Inject]
		private readonly ICGService _cgService;

		public override void HandlePointerClick(PointerEventData eventData)
		{
			HandleInteract();
		}

		public override void HandleInteract()
		{
			_cgService.PlayCG(SceneType.Gameplay, _cgMode, _cgId);
		}
	}
}
