using System;
using LuXuan.AssetManagement;
using LuXuan.AssetManagement.Unity;
using LuXuan.Audio;
using LuXuan.Audio.FMOD;
using LuXuan.Localization;
using LuXuan.NotificationTip;
using LuXuan.PopupWindow;
using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Unity;
using LuXuan.SceneManagement;
using LuXuan.SceneManagement.Unity;
using LuXuan.Sequence;
using LuXuan.UI;
using PeepingHG2.GameConfiguration;
using PeepingHG2.Manager;
using PeepingHG2.NotificationTip;
using PeepingHG2.SaveSystem;
using PeepingHG2.Steam;
using PeepingHG2.UILayer;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public sealed class LifetimeScope_Root : LifetimeScope
	{
		[SerializeField]
		private PPRootApplication m_RootApplication;

		protected override void Configure(IContainerBuilder builder)
		{
			builder.Register<IGameConfig, GameConfig>(Lifetime.Singleton);
			builder.Register<IAssetService, AssetService_Addressable>(Lifetime.Singleton);
			builder.Register<ILocalizationService, LocalizationService>(Lifetime.Singleton);
			builder.Register<IGlobalPopupWindowManager, GlobalPopupWindowManager>(Lifetime.Singleton);
			builder.Register<ILSequenceService, LSequenceService>(Lifetime.Singleton);
			Configure_UILayer(builder);
			Configure_SaveSystem(builder);
			Configure_Scene(builder);
			Configure_Audio(builder);
			Configure_NotificationTip(builder);
			Configure_Application(builder);
			builder.Register<IAchievementService, AchievementService_Steam>(Lifetime.Singleton);
		}

		private void Configure_UILayer(IContainerBuilder builder)
		{
			builder.Register<IUILayerManager, UILayerManager>(Lifetime.Singleton);
			builder.Register<IUILayerInput, UILayerInput>(Lifetime.Singleton);
		}

		private void Configure_SaveSystem(IContainerBuilder builder)
		{
			builder.Register<ISaveSettingProvider, SaveSettingProvider_ScriptableObject>(Lifetime.Singleton);
			builder.Register<SaveService_Config>(Lifetime.Singleton);
			builder.Register<SaveService_Game>(Lifetime.Singleton);
			builder.Register<SaveService_Gallery>(Lifetime.Singleton);
		}

		private void Configure_Scene(IContainerBuilder builder)
		{
			builder.Register<ISceneService, SceneService_Unity>(Lifetime.Singleton);
			builder.Register<ISceneInfoCollectionProvider, SceneInfoCollectionProvider_ScriptableObject>(Lifetime.Singleton);
			builder.Register((Func<IObjectResolver, ISceneTransition>)((IObjectResolver container) => container.Resolve<IAssetService>().InstantiatePrefabSyncByComponent<SceneTransitionController>("SceneLoad/SceneTransitionController.prefab")), Lifetime.Singleton);
		}

		private void Configure_Audio(IContainerBuilder builder)
		{
			builder.Register<ILAudioBankManager, LAudioBankManager_Fmod>(Lifetime.Singleton);
			builder.Register<ILSceneAudioManager, LSceneAudioManager_Fmod>(Lifetime.Singleton);
			builder.Register<ILMusicPlayer, LMusicPlayer>(Lifetime.Singleton);
		}

		private void Configure_NotificationTip(IContainerBuilder builder)
		{
			builder.Register<NotificationTipPresenter>(Lifetime.Singleton);
			builder.Register<INotificationTip, LuXuan.NotificationTip.NotificationTip>(Lifetime.Singleton);
			builder.Register<NotificationTipUIProvider>(Lifetime.Singleton);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<NotificationTipPresenter>();
			});
		}

		private void Configure_Application(IContainerBuilder builder)
		{
			builder.RegisterComponent(m_RootApplication).AsImplementedInterfaces();
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				m_RootApplication.Initialize(container);
			});
		}
	}
}
