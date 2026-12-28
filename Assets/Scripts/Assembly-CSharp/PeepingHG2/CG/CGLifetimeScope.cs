using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.UI;
using LuXuan.Unity.Timeline;
using PeepingHG2.DialogueSystem;
using PeepingHG2.DialogueSystem.NodeCanvas;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2.CG
{
	public class CGLifetimeScope : LifetimeScope
	{
		[SerializeField]
		private CGController _cgController;

		[SerializeField]
		private HUDController _hudController;

		[SerializeField]
		private CGSequenceProvider_Mono _cgSequenceProvider;

		[SerializeField]
		private TimelineControllerProvider_Mono _timelineControllerProvider;

		[SerializeField]
		private DialogueTimelineMediatorMono_SinglePortrait _dialogueTimelineMediator_Main;

		[SerializeField]
		private CGFreeControlTimelineMediator _cgFreeControlTimelineMediator;

		[SerializeField]
		private CGOneMoreTimeTimelineMediator _cgOneMoreTimeTimelineMediator;

		[Tooltip("（選填）如果有設置對話，會在 CG 的 LifetimeScope 下生成 DialogueManager 的類別來供 DI 使用。主要使用情境是在主選單的畫廊重播 CG 時。")]
		[SerializeField]
		private DialogueTreeControllerPool _dialogueTreeControllerPool;

		[Tooltip("（選填）如果有設置對話，會在 CG 的 LifetimeScope 下生成 DialogueManager 的類別來供 DI 使用。主要使用情境是在主選單的畫廊重播 CG 時。")]
		[SerializeField]
		private DialogueUI_SinglePortrait _dialogueUI;

		public void SetDialogueUI(DialogueUI_SinglePortrait dialogueUI)
		{
			_dialogueUI = dialogueUI;
		}

		protected override void Configure(IContainerBuilder builder)
		{
			builder.UseEntryPoints((EntryPointsBuilder entryPoints) =>
			{
				entryPoints.Add<CgHUDPresenter>();
			});
			builder.Register<CGSequencePresenter>(Lifetime.Scoped);
			builder.Register<TimelinePresenter>(Lifetime.Scoped);
			builder.RegisterBuildCallback((IObjectResolver container) =>
			{
				container.Resolve<CGSequencePresenter>();
				container.Resolve<TimelinePresenter>();
			});
			builder.Register<CGFreeControl>(Lifetime.Singleton);
			builder.Register<CGOneMoreTime>(Lifetime.Singleton);
			builder.UseComponents((ComponentsBuilder components) =>
			{
				components.AddInstance((ICGController)_cgController);
				components.AddInstance((IHUDController)_hudController);
				components.AddInstance(_cgSequenceProvider);
				components.AddInstance((ITimelineControllerProvider)_timelineControllerProvider);
				components.AddInstance((IDialogueTimelineMediator)_dialogueTimelineMediator_Main);
				components.AddInstance((ICGFreeControlTimelineMediator)_cgFreeControlTimelineMediator);
				components.AddInstance((ICGOneMoreTimeTimelineMediator)_cgOneMoreTimeTimelineMediator);
			});
			Configure_DialogueSystem(builder);
		}

		private void Configure_DialogueSystem(IContainerBuilder builder)
		{
			if (!(_dialogueUI == null) && !(_dialogueTreeControllerPool == null))
			{
				builder.Register<IDialogueNodeEditorMediatorProvider, DialogueNodeEditorMediatorProvider_NodeCanvas>(Lifetime.Singleton);
				builder.RegisterComponent(_dialogueTreeControllerPool);
				builder.Register<IDialogueTextFormatter, DialogueTextFormatter>(Lifetime.Singleton);
				builder.Register<IDialogueActorSettingProvider, DialogueActorSettingProvider_Keyword>(Lifetime.Singleton);
				builder.Register<DialogueService_SinglePortrait>(Lifetime.Singleton);
				builder.RegisterEntryPoint<DialoguePresenter_SinglePortrait>().AsSelf();
				builder.RegisterComponent((IDialogueUI_SinglePortrait)_dialogueUI);
			}
		}
	}
}
