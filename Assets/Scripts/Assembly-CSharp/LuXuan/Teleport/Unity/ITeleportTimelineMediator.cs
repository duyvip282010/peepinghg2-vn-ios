using System;

namespace LuXuan.Teleport.Unity
{
	public interface ITeleportTimelineMediator
	{
		bool IsTeleporting { get; }

		event Action BeforeTeleporting;

		event Action<TeleportDetails> OnTeleporting;

		event Action AfterTeleporting;

		void SetTeleportService(ITeleportService teleportService);

		void Teleport(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true);
	}
}
