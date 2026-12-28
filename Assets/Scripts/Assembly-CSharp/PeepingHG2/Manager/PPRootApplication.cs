using Common.Utilities;
using LuXuan.Localization;
using LuXuan.PopupWindow;
using LuXuan.UI;
using PeepingHG2.GameConfiguration;
using PeepingHG2.SaveSystem;
using PeepingHG2.Steam;
using VContainer;

namespace PeepingHG2.Manager
{
	public class PPRootApplication : Singleton<PPRootApplication>
	{
		private IObjectResolver m_ObjectResolver;

		[Inject]
		private readonly IUILayerManager _uILayerManager;

		[Inject]
		private readonly ILocalizationService _localizationService;

		[Inject]
		private readonly IGlobalPopupWindowManager _globalPopupWindowManager;

		[Inject]
		private readonly SaveService_Gallery _gallerySave;

		[Inject]
		private readonly IGameConfig _gameConfig;

		[Inject]
		private readonly IAchievementService _achievementService;

		public IUILayerManager UILayerManager => _uILayerManager;

		public ILocalizationService LocalizationService => _localizationService;

		public IGlobalPopupWindowManager GlobalPopupWindowManager => _globalPopupWindowManager;

		public SaveService_Gallery GallerySave => _gallerySave;

		public IGameConfig GameConfig => _gameConfig;

		public IAchievementService AchievementService => _achievementService;

		public void Initialize(IObjectResolver objectResolver)
		{
			m_ObjectResolver = objectResolver;
			m_ObjectResolver.Inject(this);
		}
	}
}
