using System;
using LuXuan.AssetManagement;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public class NotificationTipUIProvider : IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly INotificationTipUI _notificationTipUI;

		private const string NotificationCanvasAssetPath = "NotificationTipUI";

		public NotificationTipUIProvider(IAssetService assetService, ILocalizationService localizationService)
		{
			_assetService = assetService;
			_notificationTipUI = LoadNotificationTipUI(assetService, localizationService);
		}

		private INotificationTipUI LoadNotificationTipUI(IAssetService assetService, ILocalizationService localizationService)
		{
			NotificationTipUI notificationTipUI = assetService.InstantiatePrefabSyncByComponent<NotificationTipUI>("NotificationTipUI.prefab");
			UnityEngine.Object.DontDestroyOnLoad(notificationTipUI);
			notificationTipUI.SetLocalizationService(localizationService);
			return notificationTipUI;
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_notificationTipUI);
		}

		public INotificationTipUI Get()
		{
			return _notificationTipUI;
		}
	}
}
