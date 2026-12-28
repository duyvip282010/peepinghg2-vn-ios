using LuXuan.SceneManagement;
using PeepingHG2.CharacterCreation;
using PeepingHG2.GameConfiguration;
using PeepingHG2.MainMenu;
using PeepingHG2.SaveSelection;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public sealed class LifetimeScope_MainMenu : LifetimeScope
	{
		[SerializeField]
		private PeepingHG2.MainMenu.MainMenu _mainMenu;

		[SerializeField]
		private CharacterCreationMenu _characterCreationMenu;

		[SerializeField]
		private SaveSelectionMenu_Load _saveSelectionMenu_Load;

		[SerializeField]
		private GameConfigMenu _gameConfigMenu;

		private ISceneBuilder _sceneBuilder;

		public void SetSceneBuilder(ISceneBuilder sceneBuilder)
		{
			_sceneBuilder = sceneBuilder;
		}

		protected override void Configure(IContainerBuilder builder)
		{
			Configure_MainMenu(builder);
			Configure_CharacterCreation(builder);
			Configure_SaveSelection(builder);
			Configure_GameConfig(builder);
			builder.Register((IObjectResolver _) => _sceneBuilder, Lifetime.Singleton);
		}

		private void Configure_MainMenu(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<MainMenuPresenter>(Lifetime.Scoped);
			builder.Register<MainMenuModel>(Lifetime.Scoped);
			builder.RegisterComponent(_mainMenu);
		}

		private void Configure_CharacterCreation(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<CharacterCreationPresenter>(Lifetime.Scoped);
			builder.Register<CharacterCreationModel>(Lifetime.Scoped);
			builder.RegisterComponent(_characterCreationMenu);
		}

		private void Configure_SaveSelection(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<SaveSelectionPresenter_Load>(Lifetime.Scoped);
			builder.Register<ISaveSelection, PeepingHG2.SaveSelection.SaveSelection>(Lifetime.Scoped);
			builder.RegisterComponent(_saveSelectionMenu_Load);
		}

		private void Configure_GameConfig(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<GameConfigPresenter>(Lifetime.Scoped);
			builder.RegisterComponent(_gameConfigMenu);
		}
	}
}
