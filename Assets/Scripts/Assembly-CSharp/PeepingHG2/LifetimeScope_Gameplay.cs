using LuXuan.Character;
using LuXuan.Checker;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.SceneManagement;
using LuXuan.Sequence.Unity;
using LuXuan.Teleport;
using LuXuan.Teleport.Unity;
using LuXuan.Unity.Timeline;
using PeepingHG2.CG;
using PeepingHG2.Camera;
using PeepingHG2.Character;
using PeepingHG2.DialogueSystem;
using PeepingHG2.InteractSystem;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.SaveSystem;
using PeepingHG2.Sequence;
using PeepingHG2.Teleport;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2
{
	public sealed class LifetimeScope_Gameplay : LifetimeScope
	{
		[SerializeField]
		private LSequenceProvider_Mono _sequenceProvider;

		[SerializeField]
		private CharacterViewProvider_Mono _characterViewProvider;

		[SerializeField]
		private DialogueUI_AutoBubble _dialogueUI_AutoBubble;

		[SerializeField]
		private TimelineControllerProvider_Mono _timelineControllerProvider;

		[SerializeField]
		private PPMainApplication _mainApplication;

		protected override void Configure(IContainerBuilder builder)
		{
			Configure_LSequence(builder);
			Configure_SaveSystem(builder);
			Configure_Teleport(builder);
			Configure_InteractSystem(builder);
			Configure_DialogueSystem(builder);
			Configure_Checker(builder);
			Configure_Camera(builder);
			Configure_Character(builder);
			Configure_CG(builder);
			Configure_Keyword(builder);
			Configure_Timeline(builder);
			Configure_Application(builder);
		}

		private void Configure_LSequence(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<LSequencePresenter>();
			builder.RegisterComponent(_sequenceProvider);
		}

		private void Configure_SaveSystem(IContainerBuilder builder)
		{
			builder.Register<SaveTimelineMediatorProvider_Game>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.Register<ProgressSaveTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<SaveTimelineMediatorProvider_Game>();
				container.Resolve<ProgressSaveTimelineMediatorProvider>();
			});
		}

		private void Configure_Teleport(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<TeleportPresenter>();
			builder.Register<TeleportTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.Register<ITeleportPointProvider, TeleportPointProvider_Mono>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<TeleportTimelineMediatorProvider>();
			});
		}

		private void Configure_InteractSystem(IContainerBuilder builder)
		{
			builder.Register<InteractablePresenter>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<InteractablePresenter>();
			});
		}

		private void Configure_DialogueSystem(IContainerBuilder builder)
		{
			builder.Register<DialogueTimelineMediatorProvider_SinglePortrait>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<DialogueTimelineMediatorProvider_SinglePortrait>();
			});
			builder.Register<IDialogueUIReferenceProvider_AutoBubble, DialogueUIReferenceProvider_AutoBubble>(Lifetime.Scoped);
			builder.Register<DialogueUIReferenceLoader_AutoBubble>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<DialogueUIReferenceLoader_AutoBubble>();
			});
		}

		private void Configure_Checker(IContainerBuilder builder)
		{
			builder.Register<UniversalCheckerPresenter>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<UniversalCheckerPresenter>();
			});
		}

		private void Configure_Camera(IContainerBuilder builder)
		{
			builder.Register<CameraLoader>(Lifetime.Scoped);
			builder.Register<ICameraControlProvider, CameraControlProvider_Mono>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.Register<ICinemachineCameraControlProvider, CinemachineCameraControlProvider_Mono>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<CameraLoader>();
			});
		}

		private void Configure_Character(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<CharacterPresenter_Protagonist>();
			builder.RegisterComponent((ICharacterViewProvider)_characterViewProvider);
		}

		private void Configure_CG(IContainerBuilder builder)
		{
			builder.RegisterEntryPoint<CGPresenter>();
			builder.Register<CGTimelineMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<CGTimelineMediatorProvider>();
			});
		}

		private void Configure_Keyword(IContainerBuilder builder)
		{
			builder.Register<IKeywordCollectableProvider, KeywordCollectableProvider>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.Register<KeywordCollectableLoader>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<KeywordCollectableLoader>();
			});
		}

		private void Configure_Timeline(IContainerBuilder builder)
		{
			builder.Register<TimelinePresenter>(Lifetime.Scoped);
			builder.Register<TimelineManagerTrackMediatorProvider>(Lifetime.Scoped).WithParameter(SceneType.Gameplay);
			builder.UseComponents((ComponentsBuilder components) =>
			{
				components.AddInstance((ITimelineControllerProvider)_timelineControllerProvider);
			});
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<TimelinePresenter>();
				container.Resolve<TimelineManagerTrackMediatorProvider>();
			});
		}

		private void Configure_Application(IContainerBuilder builder)
		{
			builder.RegisterComponent(_mainApplication).AsImplementedInterfaces();
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				_mainApplication.Initialize(container);
			});
		}
	}
}
