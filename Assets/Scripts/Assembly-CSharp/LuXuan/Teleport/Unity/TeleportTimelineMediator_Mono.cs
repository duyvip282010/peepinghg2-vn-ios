using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.Teleport.Unity
{
	public class TeleportTimelineMediator_Mono : MonoBehaviour, ITeleportTimelineMediator
	{
		private ITeleportService _teleportService;

		public bool IsTeleporting => _teleportService.IsTeleporting;

		public event Action BeforeTeleporting
		{
			add
			{
				_teleportService.BeforeTeleporting += value;
			}
			remove
			{
				_teleportService.BeforeTeleporting -= value;
			}
		}

		public event Action<TeleportDetails> OnTeleporting
		{
			add
			{
				_teleportService.OnTeleporting += value;
			}
			remove
			{
				_teleportService.OnTeleporting -= value;
			}
		}

		public event Action AfterTeleporting
		{
			add
			{
				_teleportService.AfterTeleporting += value;
			}
			remove
			{
				_teleportService.AfterTeleporting -= value;
			}
		}

		public void SetTeleportService(ITeleportService teleportService)
		{
			_teleportService = teleportService;
		}

		public void Teleport(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true)
		{
			_teleportService.Teleport(sceneName, teleportPointId, playLeaveTransition, playEnterTransition).Forget();
		}
	}
}
