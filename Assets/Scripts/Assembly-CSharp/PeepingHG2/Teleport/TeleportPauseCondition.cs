using LuXuan.Pause;
using LuXuan.Teleport;

namespace PeepingHG2.Teleport
{
	public class TeleportPauseCondition : IPauseCondition
	{
		private readonly ITeleportService _teleportService;

		public TeleportPauseCondition(ITeleportService teleportService)
		{
			_teleportService = teleportService;
		}

		public bool CanPause()
		{
			return !_teleportService.IsTeleporting;
		}
	}
}
