using System;
using LuXuan.UI;
using VContainer.Unity;

namespace PeepingHG2.CharacterCreation
{
	public class CharacterCreationPresenter : IInitializable, IStartable
	{
		private readonly CharacterCreationModel _characterCreationModel;

		private readonly CharacterCreationMenu _characterCreationMenu;

		private readonly IUILayerManager _uILayerManager;

		public CharacterCreationPresenter(CharacterCreationModel characterCreationModel, CharacterCreationMenu characterCreationMenu, IUILayerManager uILayerManager)
		{
			_characterCreationModel = characterCreationModel;
			_characterCreationMenu = characterCreationMenu;
			_uILayerManager = uILayerManager;
		}

		public void Initialize()
		{
			CharacterCreationMenu characterCreationMenu = _characterCreationMenu;
			characterCreationMenu.OnButtonPressed_CreateCharacter = (Action)Delegate.Combine(characterCreationMenu.OnButtonPressed_CreateCharacter, new Action(_characterCreationModel.CreateNewCharacter));
		}

		public void Start()
		{
			_characterCreationMenu.Initialize(_uILayerManager);
		}

		public void OpenCharacterCreationMenu()
		{
			_characterCreationMenu.Open(instant: false);
		}
	}
}
