using LuXuan.UI;
using PeepingHG2.SaveSystem;
using VContainer.Unity;

namespace PeepingHG2.GameConfiguration
{
	public class GameConfigPresenter : IStartable
	{
		private readonly IGameConfig _gameConfig;

		private readonly GameConfigMenu _gameConfigMenu;

		private readonly SaveService_Config _configSave;

		private readonly IUILayerManager _uiLayerManager;

		public GameConfigPresenter(IGameConfig gameConfig, GameConfigMenu gameConfigMenu, SaveService_Config configSave, IUILayerManager uiLayerManager)
		{
			_gameConfig = gameConfig;
			_gameConfigMenu = gameConfigMenu;
			_configSave = configSave;
			_uiLayerManager = uiLayerManager;
		}

		public void Start()
		{
			_gameConfigMenu.Initialize(_gameConfig, _configSave, _uiLayerManager);
		}
	}
}
