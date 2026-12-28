using System;
using Common.Utilities;
using LuXuan.Localization;
using LuXuan.Pause;
using LuXuan.SceneManagement;
using LuXuan.Teleport;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace PeepingHG2.Pause
{
	public class PauseMenuPresenter : IStartable, IDisposable
	{
		private readonly IPauseService _pauseService;

		private readonly IPauseMenu _pauseMenu;

		private readonly ISceneBuilder _sceneBuilder;

		private readonly ILocalizationService _localizationService;

		private readonly IUILayerManager _uILayerManager;

		private readonly ITeleportService _teleportService;

		private InputAction _pauseInputAction;

		private const string _pauseInputActionName = "Pause";

		public PauseMenuPresenter(IPauseService pauseService, IPauseMenu pauseMenu, ISceneBuilder sceneBuilder, ILocalizationService localizationService, IUILayerManager uILayerManager, ITeleportService teleportService)
		{
			_pauseService = pauseService;
			_pauseMenu = pauseMenu;
			_sceneBuilder = sceneBuilder;
			_localizationService = localizationService;
			_uILayerManager = uILayerManager;
			_teleportService = teleportService;
			_pauseMenu.SetLocalization(_localizationService);
			_pauseInputAction = InputSystem.actions.FindAction("Pause");
			_pauseInputAction.performed += OnInputActionPerformed_Pause;
			_teleportService.BeforeTeleporting += BeforeTeleporting;
			_sceneBuilder.BeforeLoadAndBuild += BeforeLoadAndBuild;
		}

		public void Start()
		{
			_pauseMenu.Initialize(_uILayerManager);
		}

		public void Dispose()
		{
			_pauseInputAction.performed -= OnInputActionPerformed_Pause;
			_teleportService.BeforeTeleporting -= BeforeTeleporting;
			_sceneBuilder.BeforeLoadAndBuild -= BeforeLoadAndBuild;
		}

		private void OnInputActionPerformed_Pause(InputAction.CallbackContext context)
		{
			if (!(Singleton<PPGalleryApplication>.Instance != null) && (!(Singleton<PPMainApplication>.Instance != null) || !Singleton<PPMainApplication>.Instance.IsStoryPlaying) && _pauseService.Pause(PauseLayerConstants.PauseMenu))
			{
				_pauseMenu.Open(instant: false);
				_pauseMenu.AfterClosed += OnPauseMenuClosed;
			}
		}

		private void OnPauseMenuClosed()
		{
			_pauseMenu.AfterClosed -= OnPauseMenuClosed;
			_pauseService.Resume(PauseLayerConstants.PauseMenu);
		}

		private void BeforeLoadAndBuild(string sceneName)
		{
			_pauseMenu.Close(instant: false, checkIfOpened: true, notify: true, playAudio: false);
		}

		private void BeforeTeleporting()
		{
			_pauseMenu.Close(instant: false, checkIfOpened: false, notify: true, playAudio: false);
		}
	}
}
