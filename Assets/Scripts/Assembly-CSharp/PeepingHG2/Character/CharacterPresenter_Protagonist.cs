using System;
using LuXuan.Character;
using LuXuan.Pause;
using LuXuan.Teleport;
using VContainer.Unity;

namespace PeepingHG2.Character
{
	public class CharacterPresenter_Protagonist : IInitializable, IDisposable
	{
		private readonly CharacterView_Protagonist _view;

		private readonly Character_Protagonist _model;

		private readonly IPauseService _pauseService;

		private readonly ITeleportService _teleportService;

		private readonly CharacterPauseListener_Protagonist _pauseListener;

		public CharacterPresenter_Protagonist(ICharacterViewProvider viewProvider, ICharacterRepository characterRepository, IPauseService pauseService, ITeleportService teleportService)
		{
			_view = viewProvider.Get<CharacterView_Protagonist>();
			_model = characterRepository.Get<Character_Protagonist>();
			_pauseService = pauseService;
			_teleportService = teleportService;
			_pauseListener = new CharacterPauseListener_Protagonist(_view);
			_teleportService.OnTeleporting += OnTeleporting;
			_pauseService.RegisterListener(_pauseListener);
		}

		public void Initialize()
		{
			_model.ResetState();
			_view?.SetModel(_model);
		}

		public void Dispose()
		{
			_teleportService.OnTeleporting -= OnTeleporting;
			_pauseService.UnregisterListener(_pauseListener);
		}

		private void OnTeleporting(TeleportDetails details)
		{
			if (_view != null)
			{
				_view.Movement.SetPosition(details.Destination);
				_view.Movement.SetFacingDirection(details.FacingDirection);
				_view.Movement.StopMove();
				_view.MoveAI.StopSearchPath();
			}
		}
	}
}
