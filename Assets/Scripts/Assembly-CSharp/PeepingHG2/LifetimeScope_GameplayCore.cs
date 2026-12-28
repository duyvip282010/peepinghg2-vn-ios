using System;
using LuXuan.Character;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.Pause;
using LuXuan.SaveSystem;
using LuXuan.SceneManagement;
using LuXuan.SceneManagement.Unity;
using LuXuan.Teleport;
using LuXuan.Teleport.Unity;
using LuXuan.UI;
using LuXuan.Unity.Timeline;
using PeepingHG2.CG;
using PeepingHG2.Camera;
using PeepingHG2.Character;
using PeepingHG2.DialogueSystem;
using PeepingHG2.DialogueSystem.NodeCanvas;
using PeepingHG2.GameConfiguration;
using PeepingHG2.HUD;
using PeepingHG2.InvestigationNotes;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Pause;
using PeepingHG2.SaveSelection;
using PeepingHG2.SaveSystem;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public sealed class LifetimeScope_GameplayCore : LifetimeScope
	{
		[SerializeField]
		private HUDController _hudController;

		[SerializeField]
		private PauseMenu_Mono _pauseMenu;

		[SerializeField]
		private SaveSelectionMenu_Save _saveSelectionMenu_Save;

		[SerializeField]
		private SaveSelectionMenu_Load _saveSelectionMenu_Load;

		[SerializeField]
		private GameConfigMenu _gameConfigMenu;

		[SerializeField]
		private DialogueTreeControllerPool _dialogueTreeControllerPool;

		[SerializeField]
		private DialogueUI_SinglePortrait _dialogueUI_Main;

		[SerializeField]
		private DialogueUIPool_AutoBubble _dialogueUIPool_AutoBubble;

		[SerializeField]
		private KeywordCollectEffectPlayer _keywordCollectEffectPlayer;

		[SerializeField]
		private PeepingHG2.InvestigationNotes.InvestigationNotes _investigationNotes;

		[SerializeField]
		private PPCoreApplication _coreApplication;

		private ISceneBuilder _sceneBuilder;

		public void SetSceneBuilder(ISceneBuilder sceneBuilder)
		{
			_sceneBuilder = sceneBuilder;
		}

		protected override void Configure(IContainerBuilder builder)
		{
			Configure_HUD(builder);
			Configure_Pause(builder);
			Configure_Scene(builder);
			Configure_SaveSystem(builder);
			Configure_Teleport(builder);
			Configure_DialogueSystem(builder);
			Configure_Camera(builder);
			Configure_Character(builder);
			Configure_CG(builder);
			Configure_Keyword(builder);
			Configure_InvestigationNotes(builder);
			Configure_Timeline(builder);
			Configure_SaveSelection(builder);
			Configure_GameConfig(builder);
			Configure_Application(builder);
			builder.Register((IObjectResolver _) => _sceneBuilder, Lifetime.Singleton);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				SROptions.Current.SetContainer(container);
			});
		}

		private void Configure_HUD(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<MainHUDPresenter>().AsSelf();
			builder.RegisterComponent((IHUDController)_hudController);
		}

		private void Configure_Pause(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<PauseMenuPresenter>();
			builder.Register<IPauseService, PauseService>(Lifetime.Singleton);
			builder.RegisterComponent((IPauseMenu)_pauseMenu);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				_pauseMenu.InitializeResolver(container);
			});
		}

		private void Configure_Scene(IContainerBuilder builder)
		{
			builder.Register<SceneBuilderTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<SceneBuilderTimelineMediatorProvider>();
			});
		}

		private void Configure_SaveSystem(IContainerBuilder builder)
		{
			builder.Register<SaveTimelineMediatorProvider_Game>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.Register<ProgressSavePresenter>(Lifetime.Scoped);
			builder.Register<ProgressSaveTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.Register<IProgressSave, ProgressSave>(Lifetime.Singleton);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<SaveTimelineMediatorProvider_Game>();
				container.Resolve<ProgressSavePresenter>();
				container.Resolve<ProgressSaveTimelineMediatorProvider>();
			});
		}

		private void Configure_Teleport(IContainerBuilder builder)
		{
			builder.Register<TeleportTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.Register<ITeleportService, TeleportService>(Lifetime.Singleton);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<TeleportTimelineMediatorProvider>();
			});
		}

		private void Configure_DialogueSystem(IContainerBuilder builder)
		{
			builder.Register<IDialogueNodeEditorMediatorProvider, DialogueNodeEditorMediatorProvider_NodeCanvas>(Lifetime.Singleton);
			builder.Register<DialogueTreeProvider_NodeCanvas>(Lifetime.Singleton);
			builder.RegisterComponent(_dialogueTreeControllerPool);
			builder.Register<DialogueTextFormatter>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
			builder.Register<IDialogueActorSettingProvider, DialogueActorSettingProvider_Keyword>(Lifetime.Singleton);
			builder.Register<DialogueService_SinglePortrait>(Lifetime.Singleton);
			builder.RegisterEntryPoint<DialoguePresenter_SinglePortrait>().AsSelf();
			builder.Register<DialogueTimelineMediatorProvider_SinglePortrait>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<DialogueTimelineMediatorProvider_SinglePortrait>();
			});
			builder.RegisterComponent((IDialogueUI_SinglePortrait)_dialogueUI_Main);
			builder.Register<DialogueService_AutoBubble>(Lifetime.Singleton);
			builder.Register<IDialogueControllerPool_AutoBubble, DialogueControllerPool_AutoBubble>(Lifetime.Singleton);
			builder.Register<DialoguePresenterFactory_AutoBubble>(Lifetime.Singleton);
			builder.RegisterComponent((IDialogueUIPool_AutoBubble)_dialogueUIPool_AutoBubble);
			builder.Register<IDialogueUIReferenceRepository_AutoBubble, DialogueUIReferenceRepository_AutoBubble>(Lifetime.Singleton);
		}

		private void Configure_Camera(IContainerBuilder builder)
		{
			builder.Register<CameraService>(Lifetime.Singleton);
			builder.Register<CameraControlRepository>(Lifetime.Singleton);
			builder.Register<CinemachineCameraControlRepository>(Lifetime.Singleton);
		}

		private void Configure_Character(IContainerBuilder builder)
		{
			builder.Register((Func<IObjectResolver, ICharacterRepository>)((IObjectResolver _) =>
			{
				CharacterRepository characterRepository = new CharacterRepository();
				characterRepository.Add(new Character_Protagonist(CharacterEnum.Protagonist, "Protagonist"));
				return characterRepository;
			}), Lifetime.Singleton);
		}

		private void Configure_CG(IContainerBuilder builder)
		{
			builder.Register<ICGService, CGService>(Lifetime.Singleton);
			builder.Register<CGSettingsProvider>(Lifetime.Singleton);
			builder.Register<CGControllerFactory>(Lifetime.Singleton);
			builder.Register<CGTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<CGTimelineMediatorProvider>();
			});
		}

		private void Configure_Keyword(IContainerBuilder builder)
		{
			builder.Register<KeywordSavePresenter>(Lifetime.Singleton);
			builder.Register<IKeywordRepository, KeywordRepository>(Lifetime.Singleton);
			builder.Register<IKeywordCollectableRepository, KeywordCollectableRepository>(Lifetime.Singleton);
			builder.Register<IKeywordCollectableProvider, KeywordCollectableProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.Register<KeywordCollectableLoader>(Lifetime.Scoped);
			builder.RegisterComponent((IKeywordCollectEffectPlayer)_keywordCollectEffectPlayer);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<KeywordSavePresenter>();
				container.Resolve<KeywordCollectableLoader>();
			});
		}

		private void Configure_InvestigationNotes(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<InvestigationNotePresenter>();
			builder.Register<IInvestigationNoteDataProvider, InvestigationNoteDataProvider>(Lifetime.Singleton);
			builder.RegisterComponent((IInvestigationNotes)_investigationNotes);
		}

		private void Configure_Timeline(IContainerBuilder builder)
		{
			builder.Register<TimelineManager>(Lifetime.Singleton);
			builder.Register<TimelinePresenter>(Lifetime.Scoped);
			builder.Register<TimelineManagerTrackMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.Register<ITimelineControllerProvider, TimelineControllerProvider>(Lifetime.Scoped).WithParameter(SceneType.GameplayCore);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<TimelinePresenter>();
				container.Resolve<TimelineManagerTrackMediatorProvider>();
			});
		}

		private void Configure_SaveSelection(IContainerBuilder builder)
		{
			builder.UseEntryPoints((EntryPointsBuilder entryPoints) =>
			{
				entryPoints.Add<SaveSelectionPresenter_Save>();
				entryPoints.Add<SaveSelectionPresenter_Load>();
			});
			builder.Register<ISaveSelection, PeepingHG2.SaveSelection.SaveSelection>(Lifetime.Singleton);
			builder.UseComponents((ComponentsBuilder components) =>
			{
				components.AddInstance(_saveSelectionMenu_Save);
				components.AddInstance(_saveSelectionMenu_Load);
			});
		}

		private void Configure_GameConfig(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<GameConfigPresenter>();
			builder.RegisterComponent(_gameConfigMenu);
		}

		private void Configure_Application(IContainerBuilder builder)
		{
			builder.RegisterComponent(_coreApplication).AsImplementedInterfaces();
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				_coreApplication.Initialize(container);
			});
		}
	}
}
