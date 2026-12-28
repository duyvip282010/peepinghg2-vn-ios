using System;
using LuXuan.Pause;
using LuXuan.Teleport;
using PeepingHG2.Pause;
using VContainer.Unity;

namespace PeepingHG2.Teleport
{
	public class TeleportPresenter : IInitializable, IDisposable
	{
		private readonly ITeleportService _teleportService;

		private readonly ITeleportPointProvider _teleportPointProvider;

		private readonly IPauseService _pauseService;

		private readonly TeleportPauseCondition _teleportPauseCondition;

		public TeleportPresenter(ITeleportService teleportService, ITeleportPointProvider teleportPointProvider, IPauseService pauseService)
		{
			_teleportService = teleportService;
			_teleportPointProvider = teleportPointProvider;
			_pauseService = pauseService;
			_teleportPauseCondition = new TeleportPauseCondition(_teleportService);
		}

		public void Initialize()
		{
			_teleportService.SetTeleportPoints(_teleportPointProvider.GetAll());
			_teleportService.BeforeTeleporting += BeforeTeleporting;
			_teleportService.AfterTeleporting += AfterTeleporting;
		}

		public void Dispose()
		{
			_teleportService.BeforeTeleporting -= BeforeTeleporting;
			_teleportService.AfterTeleporting -= AfterTeleporting;
		}

		private void BeforeTeleporting()
		{
			_pauseService.Pause(PauseLayerConstants.Teleport, _teleportPauseCondition);
		}

		private void AfterTeleporting()
		{
			_pauseService.Resume(PauseLayerConstants.Teleport, _teleportPauseCondition);
		}
	}
}
