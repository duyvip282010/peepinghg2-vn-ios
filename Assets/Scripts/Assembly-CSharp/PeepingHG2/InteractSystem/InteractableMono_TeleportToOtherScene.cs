using Cysharp.Threading.Tasks;
using LuXuan.InteractSystem;
using LuXuan.Teleport;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_TeleportToOtherScene : InteractableMono
	{
		[Header("Action")]
		[SerializeField]
		private string _sceneName;

		[SerializeField]
		private string _teleportPointId;

		[Inject]
		private readonly ITeleportService _teleportService;

		public override void OnStartInteract(IInteractor interactor)
		{
			_teleportService.TeleportToOtherScene(_sceneName, _teleportPointId).Forget();
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
