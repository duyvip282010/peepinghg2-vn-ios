using System;
using Cysharp.Threading.Tasks;

namespace LuXuan.Teleport
{
	public interface ITeleportService
	{
		bool IsTeleporting { get; }

		event Action BeforeTeleporting;

		event Action<TeleportDetails> OnTeleporting;

		event Action AfterTeleporting;

		void SetTeleportPoints(ITeleportPoint[] teleportPoints);

		UniTask Teleport(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true);

		UniTask TeleportToSameScene(string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true);

		UniTask TeleportToOtherScene(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true);
	}
}
