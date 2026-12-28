using System;
using LuXuan.Pause;
using LuXuan.UI;
using PeepingHG2.Pause;
using VContainer.Unity;

namespace PeepingHG2.CG
{
	public class CGPresenter : IInitializable, IDisposable
	{
		private readonly ICGService _cgService;

		private readonly IPauseService _pauseService;

		private readonly IHUDController _hudController;

		private readonly CGPauseCondition _pauseCondition;

		public CGPresenter(ICGService cgService, IPauseService pauseService, IHUDController hudController)
		{
			_cgService = cgService;
			_pauseService = pauseService;
			_pauseCondition = new CGPauseCondition(_cgService);
			_hudController = hudController;
			_cgService.OnStart += OnStart;
			_cgService.OnLoading += OnLoading;
			_cgService.OnUnloading += OnUnloading;
			_cgService.OnFinish += OnFinish;
			_cgService.OnStop += OnStop;
		}

		public void Initialize()
		{
		}

		public void Dispose()
		{
			_cgService.OnStart -= OnStart;
			_cgService.OnLoading -= OnLoading;
			_cgService.OnUnloading -= OnUnloading;
			_cgService.OnFinish -= OnFinish;
			_cgService.OnStop -= OnStop;
		}

		private void OnStart(CGMode cgMode, string cgId)
		{
			_pauseService.Pause(PauseLayerConstants.CG, _pauseCondition);
		}

		private void OnLoading(CGMode cgMode, string cgId)
		{
			_hudController.HideAll(instant: true);
		}

		private void OnUnloading(CGMode cgMode, string cgId)
		{
			_hudController.ShowAll(instant: true);
		}

		private void OnFinish(CGMode cgMode, string cgId)
		{
			_pauseService.Resume(PauseLayerConstants.CG, _pauseCondition);
		}

		private void OnStop(CGMode cgMode, string cgId)
		{
			_pauseService.Resume(PauseLayerConstants.CG, _pauseCondition);
		}
	}
}
