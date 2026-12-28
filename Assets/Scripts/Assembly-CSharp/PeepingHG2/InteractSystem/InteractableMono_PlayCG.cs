using LuXuan.InteractSystem;
using LuXuan.SceneManagement;
using PeepingHG2.CG;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_PlayCG : InteractableMono
	{
		[SerializeField]
		private CGMode _cgMode;

		[SerializeField]
		private string _cgId;

		[Inject]
		private readonly ICGService _cgService;

		public override void OnStartInteract(IInteractor interactor)
		{
			_cgService.PlayCG(SceneType.Gameplay, _cgMode, _cgId);
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
