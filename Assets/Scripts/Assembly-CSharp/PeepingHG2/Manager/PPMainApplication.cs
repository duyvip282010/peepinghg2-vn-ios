using System;
using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem.SinglePortrait;
using LuXuan.Localization;
using LuXuan.NotificationTip;
using LuXuan.PopupWindow;
using LuXuan.SceneManagement;
using LuXuan.UI;
using NodeCanvas.DialogueTrees;
using PeepingHG2.DialogueSystem.NodeCanvas;
using PeepingHG2.Event;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace PeepingHG2.Manager
{
	public class PPMainApplication : Singleton<PPMainApplication>, IStartable
	{
		private IObjectResolver m_ObjectResolver;

		[Inject]
		private readonly DialogueService_SinglePortrait m_DialogueService;

		[Inject]
		private readonly ISceneBuilder _sceneBuilder;

		[Inject]
		private readonly ISceneService _sceneService;

		[Inject]
		private readonly NotificationTipUIProvider m_NotificationTipUIProvider;

		[SerializeField]
		private PPSceneFinder m_SceneFinder;

		private const int MANAGER_COUNT = 17;

		private int m_ReloadedManagerCount;

		public PPSimpleEvent OnMonitorModeChanged;

		private bool m_IsMonitorActive;

		private bool m_IsOpeningCinematicPending;

		public PPSimpleEvent OnDialogueComplete;

		private readonly Queue<DialogueTree> m_PendingSkillShopStories = new Queue<DialogueTree>();

		private PPSimpleEvent m_OnSpecificDialogueComplete;

		private string m_NotFoundDialogueId;

		private PPStorySkipFilter m_StorySkipFilter;

		private string m_RunningDialogueId;

		public IUILayerManager UILayerManager => Singleton<PPRootApplication>.Instance.UILayerManager;

		public ILocalizationService LocalizationService => Singleton<PPRootApplication>.Instance.LocalizationService;

		public IGlobalPopupWindowManager GlobalPopupWindowManager => Singleton<PPRootApplication>.Instance.GlobalPopupWindowManager;

		public PPAudioManager AudioManager { get; private set; }

		public PPBgmManager BgmManager { get; private set; }

		public PPAmbienceManager AmbienceManager { get; private set; }

		public PPGameTimeManager GameTimeManager { get; private set; }

		public PPCharacterSettingManager CharacterSettingManager { get; private set; }

		public PPStoryManager StoryManager { get; private set; }

		public PPInteractableManager InteractableManager { get; private set; }

		public PPTravelGateManager TravelGateManager { get; private set; }

		public PPGameManager GameManager { get; private set; }

		public PPKeywordManager KeywordManager { get; private set; }

		public PPMessengerManager MessengerManager { get; private set; }

		public PPTimeReactiveManager TimeReactiveManager { get; private set; }

		public PPTaskManager TaskManager { get; private set; }

		public PPComputerUnreadState ComputerUnreadState { get; private set; }

		public PPWebpageManager WebpageManager { get; private set; }

		public PPXManager XManager { get; private set; }

		public PPMonitorManager MonitorManager { get; private set; }

		public PPPetCameraManager PetCameraManager { get; private set; }

		public PPSaveLoadManager SaveLoadManager { get; private set; }

		public PPMagneticManager MagneticManager { get; private set; }

		public PPManualManager ManualManager { get; private set; }

		public PPSkillManager SkillManager { get; private set; }

		public PPNotificationManager NotificationManager { get; private set; }

		public INotificationTip NotificationTip { get; private set; }

		public PPDialogueHistoryManager DialogueHistoryManager { get; private set; }

		public PPAchievementManager AchievementManager { get; private set; }

		public bool IsReloadComplete => m_ReloadedManagerCount >= 17;

		public bool IsMonitorActive => m_IsMonitorActive;

		public bool IsDialogueRunning
		{
			get
			{
				if (m_DialogueService != null)
				{
					return m_DialogueService.IsDialogueRunning();
				}
				return false;
			}
		}

		public bool IsStoryPlaying
		{
			get
			{
				if (!IsDialogueRunning)
				{
					return m_IsOpeningCinematicPending;
				}
				return true;
			}
		}

		public bool IsSkippingStory => m_StorySkipFilter != null;

		public bool CanSkipCurrentStory
		{
			get
			{
				if (m_StorySkipFilter != null)
				{
					return false;
				}
				if (!IsDialogueRunning || string.IsNullOrEmpty(m_RunningDialogueId))
				{
					return false;
				}
				PPStoryModel pPStoryModel = StoryManager?.CurrentTriggerStoryModel;
				if (pPStoryModel == null || pPStoryModel.NeedModel == null || !pPStoryModel.NeedModel.IsMonitor)
				{
					return false;
				}
				if (pPStoryModel.GetStoryId(triggerTimesPlus: false) != m_RunningDialogueId)
				{
					return false;
				}
				if (Singleton<PPCharacterCGView>.Instance != null && Singleton<PPCharacterCGView>.Instance.IsShowing)
				{
					return false;
				}
				if (Singleton<PPDualCharacterCGView>.Instance != null && Singleton<PPDualCharacterCGView>.Instance.IsShowing)
				{
					return false;
				}
				if (Singleton<PPTransitionView>.Instance != null && Singleton<PPTransitionView>.Instance.IsPlaying)
				{
					return false;
				}
				return true;
			}
		}

		public bool CanReloadGameplayScene
		{
			get
			{
				if (_sceneBuilder != null)
				{
					return !_sceneBuilder.IsLoadAndBuilding;
				}
				return false;
			}
		}

		public event Action<string> OnDialogueStarted;

		public void Initialize(IObjectResolver objectResolver)
		{
			m_ObjectResolver = objectResolver;
			m_ObjectResolver.Inject(this);
			m_DialogueService.OnDialogueEnd += HandleDialogueEnd;
			m_DialogueService.OnDialogueStop += HandleDialogueStop;
			m_DialogueService.OnDialogueNotFound += HandleDialogueNotFound;
			if (m_ObjectResolver.TryResolve<SaveService_Game>(out var resolved))
			{
				SaveLoadManager = new PPSaveLoadManager(this, resolved);
			}
		}

		void IStartable.Start()
		{
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			instance.Init();
			AudioManager = PPAudioManager.Create();
			GameTimeManager = PPGameTimeManager.Create(m_SceneFinder.TimeManagerTokens);
			CharacterSettingManager = PPCharacterSettingManager.Create(m_SceneFinder.DefaultCharacterSettingsMeta, m_SceneFinder.EventCharacterSettingsMeta, instance.DialogueActorSettingProvider, m_SceneFinder.CharacterDatabase);
			StoryManager = PPStoryManager.Create(m_SceneFinder.MainStoriesMeta, m_SceneFinder.IoriStoriesMeta, m_SceneFinder.RinStoriesMeta, m_SceneFinder.HimariStoriesMeta, m_SceneFinder.WorkStateMapEventMeta, m_SceneFinder.HintSettingsMeta);
			GameManager = PPGameManager.Create(Singleton<PPCoreApplication>.Instance.DialogueTextFormatter, m_SceneFinder.BuildConfig, m_SceneFinder.GameModelSettingsMeta, m_SceneFinder.ItemsMeta, m_SceneFinder.ButtonShopMeta);
			InteractableManager = PPInteractableManager.Create(m_SceneFinder);
			TravelGateManager = PPTravelGateManager.Create(m_SceneFinder);
			KeywordManager = PPKeywordManager.Create(m_SceneFinder.KeywordsMeta);
			TaskManager = PPTaskManager.Create(m_SceneFinder.TaskSettingsMeta);
			MessengerManager = PPMessengerManager.Create(m_SceneFinder.PortraitDatabase, m_SceneFinder.MessengerSettingsMeta);
			TimeReactiveManager = PPTimeReactiveManager.Create(m_SceneFinder);
			WebpageManager = PPWebpageManager.Create(m_SceneFinder.WebpageSettingsData);
			XManager = PPXManager.Create(m_SceneFinder.XSettingsMeta, m_SceneFinder.SocialMediaPhotoLibrary);
			MonitorManager = PPMonitorManager.Create(m_SceneFinder.MonitoredAreas, m_SceneFinder.MonitorViews);
			ComputerUnreadState = new PPComputerUnreadState(MessengerManager, TaskManager, MonitorManager.RedDot);
			PetCameraManager = PPPetCameraManager.Create(m_SceneFinder.PetCameraVideoData);
			MagneticManager = PPMagneticManager.Create();
			ManualManager = PPManualManager.Create(m_SceneFinder.ManualSettingsMeta);
			SkillManager = PPSkillManager.Create(m_SceneFinder.SkillTreeMeta);
			NotificationTip = new LuXuan.NotificationTip.NotificationTip();
			NotificationManager = PPNotificationManager.Create(NotificationTip);
			DialogueHistoryManager = PPDialogueHistoryManager.Create();
			BgmManager = PPBgmManager.Create(m_SceneFinder.BgmSettingsMeta);
			AmbienceManager = PPAmbienceManager.Create(m_SceneFinder.AmbienceSettingsMeta);
			AchievementManager = PPAchievementManager.Create(Singleton<PPRootApplication>.Instance.AchievementService, m_SceneFinder.AchievementMeta, m_SceneFinder.SkillTreeMeta);
			SubscribeEvent();
			IUILayerManager uILayerManager = Singleton<PPRootApplication>.Instance.UILayerManager;
			m_SceneFinder.Page.Init(uILayerManager);
			m_SceneFinder.Menu.Init(uILayerManager);
			m_SceneFinder.DialogueHistory.Init(uILayerManager);
			m_SceneFinder.TempActionView.Init(uILayerManager);
			m_SceneFinder.HUDView.Init();
			bool loadOnDemand = m_SceneFinder.DesignConfig != null && m_SceneFinder.DesignConfig.LoadSpineOnDemand;
#if UNITY_IOS && !UNITY_EDITOR
			// Keep native razor-sharp resolution while preventing iPhone 7 Plus (3GB RAM) OOM.
			loadOnDemand = true;
#endif
			m_SceneFinder.DialoguePortraitView.Init(m_SceneFinder.SpineSkeletonSettingsMeta, loadOnDemand);
			m_SceneFinder.CharacterCGView.Init(m_SceneFinder.CharacterCGSettingsMeta, loadOnDemand);
			m_SceneFinder.DualCharacterCGView.Init(m_SceneFinder.CharacterCGSettingsMeta);
			if (Singleton<PPSecondaryCGView>.Instance != null)
			{
				Singleton<PPSecondaryCGView>.Instance.Init(m_SceneFinder.CharacterCGSettingsMeta);
			}
			m_SceneFinder.TransitionView.Init();
			m_NotificationTipUIProvider?.Get().Init(NotificationTip);
			Reload();
		}

		private void SubscribeEvent()
		{
			StoryManager.OnStoryEventChanged += HandleStoryEventChanged;
			GameTimeManager.OnTimeOfDayChanged += HandleTimeOfDayChanged;
			GameTimeManager.OnWeekdayChanged += HandleWeekdayChanged;
			StoryManager.OnConditionIdChangedWithId += HandleConditionIdChanged;
			GameManager.GameModel.OnWorkStatePromoted += HandleWorkStatePromoted;
			GameManager.GameModel.OnWorkStateChanged += HandleWorkStateChanged;
			GameManager.OnBagItemListUpdated += HandleItemChanged;
			BgmManager.SubscribeEvents();
			AmbienceManager.SubscribeEvents();
			AchievementManager.SubscribeEvents();
		}

		public void Reload()
		{
			m_ReloadedManagerCount = 0;
			m_PendingSkillShopStories.Clear();
			SavedRecordData_Game savedRecordData_Game = SaveLoadManager?.GetLoadedData();
			AchievementManager.SetNotReady();
			EndStorySkip(closeTransition: false);
			Singleton<PPCoreApplication>.Instance?.SetDialoguePlaybackMode(DialoguePlaybackMode.Manual);
			m_IsOpeningCinematicPending = m_SceneFinder.OpeningCinematicLoader != null && (SaveLoadManager == null || !SaveLoadManager.HasSeenOpeningCinematic);
			if (!m_IsOpeningCinematicPending && m_SceneFinder.OpeningCinematicLoader != null)
			{
				m_SceneFinder.OpeningCinematicLoader.Dismiss();
			}
			PPClozeNoteProgress.LoadFrom(savedRecordData_Game?.ClozeCompletedSentenceKeys, savedRecordData_Game?.ClozeBlankAnswers);
			if (Singleton<PPNodeAction>.Instance != null)
			{
				Singleton<PPNodeAction>.Instance.CancelMission();
				Singleton<PPNodeAction>.Instance.ClearItemShowcase();
				Singleton<PPNodeAction>.Instance.ClearComicPage();
			}
			AudioManager.Reload();
			AudioManager.StopVoice();
			BgmManager.Reload();
			AmbienceManager.Reload();
			GameTimeManager.Reload(savedRecordData_Game, HandleManagerReload);
			GameManager.Reload(savedRecordData_Game, HandleManagerReload);
			CharacterSettingManager.Reload(savedRecordData_Game, HandleManagerReload);
			StoryManager.Reload(savedRecordData_Game, HandleManagerReload);
			InteractableManager.Reload(savedRecordData_Game, HandleManagerReload);
			KeywordManager.Reload(savedRecordData_Game, HandleManagerReload);
			MessengerManager.Reload(savedRecordData_Game, HandleManagerReload);
			TimeReactiveManager.Reload(savedRecordData_Game, HandleManagerReload);
			TaskManager.Reload(savedRecordData_Game, HandleManagerReload);
			WebpageManager.Reload(savedRecordData_Game, HandleManagerReload);
			XManager.Reload(savedRecordData_Game, HandleManagerReload);
			MonitorManager.Reload(savedRecordData_Game, HandleManagerReload);
			PetCameraManager.Reload(savedRecordData_Game, HandleManagerReload);
			MagneticManager.Reload(savedRecordData_Game, HandleManagerReload);
			ManualManager.Reload(savedRecordData_Game, HandleManagerReload);
			SkillManager.Reload(savedRecordData_Game, HandleManagerReload);
			NotificationManager.Reload(savedRecordData_Game, HandleManagerReload);
		}

		protected override void OnDestroy()
		{
			try
			{
				SaveLoadManager?.Dispose();
			}
			catch (Exception arg)
			{
				PPLog.Error($"[PPMainApplication] 釋放 SaveLoadManager 失敗：{arg}");
			}
			BgmManager?.UnsubscribeEvents();
			AmbienceManager?.UnsubscribeEvents();
			AchievementManager?.UnsubscribeEvents();
			AudioManager?.StopAllLoops(0.5f);
			AudioManager?.StopVoice();
			StoryManager.OnStoryEventChanged -= HandleStoryEventChanged;
			GameManager.GameModel.OnWorkStatePromoted -= HandleWorkStatePromoted;
			GameManager.GameModel.OnWorkStateChanged -= HandleWorkStateChanged;
			GameManager.Dispose();
			if (m_DialogueService != null)
			{
				m_DialogueService.OnDialogueEnd -= HandleDialogueEnd;
				m_DialogueService.OnDialogueStop -= HandleDialogueStop;
				m_DialogueService.OnDialogueNotFound -= HandleDialogueNotFound;
			}
			base.OnDestroy();
		}

		private void OnApplicationQuit()
		{
			SaveLoadManager?.FlushPendingAutoSave();
		}

		private void HandleManagerReload()
		{
			m_ReloadedManagerCount++;
			if (m_ReloadedManagerCount == 17)
			{
				RunAllCompletedEvents();
				HandleStoryEventChanged();
				SavedRecordData_Game data = SaveLoadManager?.GetLoadedData();
				InteractableManager.Reload(data);
				MonitorManager.RedDot.SetReady();
				ReconcileWorkPerformanceAfterReload();
				if (m_SceneFinder.ClozeNoteMeta != null && Singleton<PPNodeAction>.Instance != null)
				{
					Singleton<PPNodeAction>.Instance.UnlockGalleries(m_SceneFinder.ClozeNoteMeta.GetEarnedGalleryIds());
				}
				SkillManager.UnlockAllSkillsLearnedGalleries();
				AchievementManager.SetReadyAndEvaluateAll();
				m_SceneFinder.HUDView.RefreshAll();
				SaveLoadManager?.Init();
				CheckPartyRetriggerAfterReload();
				if (m_IsOpeningCinematicPending)
				{
					PlayOpeningCinematic();
					return;
				}
				BgmManager.SetReadyAndResolve();
				AmbienceManager.SetReadyAndResolve();
			}
		}

		private void PlayOpeningCinematic()
		{
			InteractableManager.SetDialogueStarted(started: true);
			m_SceneFinder.HUDView.SetVisible(visible: false);
			m_SceneFinder.OpeningCinematicLoader.Play(() =>
			{
				m_IsOpeningCinematicPending = false;
				m_SceneFinder.HUDView.SetVisible(visible: true);
				SaveLoadManager?.MarkOpeningCinematicSeen();
				BgmManager.SetReadyAndResolve();
				AmbienceManager.SetReadyAndResolve();
				CheckAutoTriggerStory();
				if (!m_DialogueService.IsDialogueRunning())
				{
					InteractableManager.SetDialogueStarted(started: false);
				}
			});
		}

		private void ReconcileWorkPerformanceAfterReload()
		{
			PPGameModel gameModel = GameManager.GameModel;
			int workPerformance = gameModel.WorkPerformance;
			PPWorkState workState = gameModel.WorkState;
			gameModel.ReconcileWorkPerformance(TaskManager.GetCompletedStoryTaskPerformance());
			if (gameModel.WorkPerformance != workPerformance || gameModel.WorkState != workState)
			{
				PPLog.Warning($"[PPMainApplication] 讀檔校正業績：{workPerformance} → {gameModel.WorkPerformance}，職級 {workState} → {gameModel.WorkState}");
			}
		}

		private void CheckPartyRetriggerAfterReload()
		{
			PPStoryModel pPStoryModel = GameManager.TryGetDuePartyStoryModel();
			if (pPStoryModel != null)
			{
				if (IsDialogueRunning)
				{
					GameManager.TryTriggerLocationStory();
				}
				else
				{
					TriggerStoryByModel(pPStoryModel);
				}
			}
		}

		private void RunAllCompletedEvents()
		{
			PPWeekday weekDay = GameTimeManager.GameTime.WeekDay;
			PPTimeOfDay timeOfDay = GameTimeManager.GameTime.TimeOfDay;
			foreach (string key in StoryManager.CompletedEventIdDic.Keys)
			{
				PPCharacterSettingModel settingByEvent = CharacterSettingManager.GetSettingByEvent(key);
				if (settingByEvent != null)
				{
					UpdateSceneCharacter(settingByEvent, weekDay, timeOfDay);
				}
			}
		}

		private void HandleStoryEventChanged()
		{
			UpdateSceneCharacterBySetting();
			CheckAutoTriggerStory();
		}

		private void CheckAutoTriggerStory()
		{
			if (!m_IsOpeningCinematicPending)
			{
				PPStoryModel pPStoryModel = StoryManager.TryGetStoryModelByTriggerId("");
				if (pPStoryModel != null)
				{
					TriggerStoryByModel(pPStoryModel);
				}
			}
		}

		private void HandleTimeOfDayChanged()
		{
			UpdateSceneCharacterBySetting();
		}

		private void HandleWeekdayChanged()
		{
			UpdateSceneCharacterBySetting();
		}

		private void HandleConditionIdChanged(string conditionId)
		{
			if (!PPAudioTrackManagerBase.IsAudioOnlyCondition(conditionId))
			{
				UpdateSceneCharacterBySetting();
				CheckAutoTriggerStory();
			}
		}

		private void HandleItemChanged()
		{
			UpdateSceneCharacterBySetting();
		}

		private void HandleWorkStatePromoted(PPWorkState newWorkState)
		{
			IReadOnlyList<string> nextConditionIdsForState = GameManager.GameModel.GetNextConditionIdsForState(newWorkState);
			if (nextConditionIdsForState == null)
			{
				return;
			}
			foreach (string item in nextConditionIdsForState)
			{
				StoryManager.AddCompletedConditionId(item);
			}
		}

		private void HandleWorkStateChanged()
		{
			PPWorkState workState = GameManager.GameModel.WorkState;
			List<string> workStateEventIds = StoryManager.GetWorkStateEventIds(workState);
			if (workStateEventIds == null)
			{
				return;
			}
			foreach (string item in workStateEventIds)
			{
				TriggerStoryByEventId(item);
			}
		}

		public void UpdateSceneCharacterBySetting()
		{
			PPWeekday weekDay = GameTimeManager.GameTime.WeekDay;
			PPTimeOfDay timeOfDay = GameTimeManager.GameTime.TimeOfDay;
			foreach (PPCharacterSettingModel characterSettingLayer in GetCharacterSettingLayers())
			{
				UpdateSceneCharacter(characterSettingLayer, weekDay, timeOfDay);
			}
		}

		public List<PPCharacterSettingModel> GetCharacterSettingLayers()
		{
			List<PPCharacterSettingModel> list = new List<PPCharacterSettingModel>();
			PPCharacterSettingModel settingByChapter = CharacterSettingManager.GetSettingByChapter(StoryManager.MainStoryModel.Chapter, StoryManager.MainStoryModel.Part);
			if (settingByChapter != null)
			{
				list.Add(settingByChapter);
			}
			string[] array = new string[4]
			{
				StoryManager.MainStoryModel.EventId,
				StoryManager.IoriStoryModel.EventId,
				StoryManager.RinStoryModel.EventId,
				StoryManager.HimariStoryModel.EventId
			};
			foreach (string eventId in array)
			{
				PPCharacterSettingModel settingByEvent = CharacterSettingManager.GetSettingByEvent(eventId);
				if (settingByEvent != null)
				{
					list.Add(settingByEvent);
				}
			}
			return list;
		}

		public Dictionary<string, PPCharacterSlotPlacement> SimulateCharacterPlacements(PPWeekday weekday, PPTimeOfDay timeOfDay)
		{
			List<PPCharacterSettingModel> characterSettingLayers = GetCharacterSettingLayers();
			return SimulateCharacterPlacements(weekday, timeOfDay, characterSettingLayers, CollectPlacementActorIds(characterSettingLayers));
		}

		public static HashSet<string> CollectPlacementActorIds(List<PPCharacterSettingModel> layers)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (PPCharacterSettingModel layer in layers)
			{
				foreach (PPCharacterWeekdaySettingModel value in layer.WeekdaySettingsDic.Values)
				{
					foreach (PPCharacterTimeOfDaySettingModel value2 in value.TimeOfDaySettingsDic.Values)
					{
						foreach (PPCharacterPositionSettingModel positionSetting in value2.PositionSettings)
						{
							hashSet.Add(positionSetting.ActorId);
						}
					}
				}
			}
			return hashSet;
		}

		public Dictionary<string, PPCharacterSlotPlacement> SimulateCharacterPlacements(PPWeekday weekday, PPTimeOfDay timeOfDay, List<PPCharacterSettingModel> layers, HashSet<string> actorIds)
		{
			Dictionary<string, PPCharacterSlotPlacement> dictionary = new Dictionary<string, PPCharacterSlotPlacement>(actorIds.Count);
			foreach (string actorId in actorIds)
			{
				dictionary[actorId] = new PPCharacterSlotPlacement
				{
					LocationType = PPLocationType.None,
					State = string.Empty
				};
			}
			foreach (PPCharacterSettingModel layer in layers)
			{
				if (!layer.WeekdaySettingsDic.TryGetValue(weekday, out var value) || !value.TimeOfDaySettingsDic.TryGetValue(timeOfDay, out var value2))
				{
					continue;
				}
				foreach (PPCharacterPositionSettingModel positionSetting in value2.PositionSettings)
				{
					if (actorIds.Contains(positionSetting.ActorId) && InteractableManager.IsPositionSettingConditionMet(positionSetting))
					{
						dictionary[positionSetting.ActorId] = new PPCharacterSlotPlacement
						{
							LocationType = positionSetting.LocationType,
							State = (positionSetting.LocationType.IsShow() ? positionSetting.State : string.Empty)
						};
					}
				}
			}
			return dictionary;
		}

		public List<PPCharacterPositionSettingModel> GetCurrentEventCharacterSettingModelsByActorId(string actorId)
		{
			List<PPCharacterPositionSettingModel> list = new List<PPCharacterPositionSettingModel>();
			string eventId = StoryManager.MainStoryModel.EventId;
			PPCharacterSettingModel settingByEvent = CharacterSettingManager.GetSettingByEvent(eventId);
			if (settingByEvent != null)
			{
				List<PPCharacterPositionSettingModel> list2 = settingByEvent.TryGetPositionSettingModelByActorId(actorId);
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
			string eventId2 = StoryManager.IoriStoryModel.EventId;
			settingByEvent = CharacterSettingManager.GetSettingByEvent(eventId2);
			if (settingByEvent != null)
			{
				List<PPCharacterPositionSettingModel> list3 = settingByEvent.TryGetPositionSettingModelByActorId(actorId);
				if (list3 != null)
				{
					list.AddRange(list3);
				}
			}
			string eventId3 = StoryManager.RinStoryModel.EventId;
			settingByEvent = CharacterSettingManager.GetSettingByEvent(eventId3);
			if (settingByEvent != null)
			{
				List<PPCharacterPositionSettingModel> list4 = settingByEvent.TryGetPositionSettingModelByActorId(actorId);
				if (list4 != null)
				{
					list.AddRange(list4);
				}
			}
			string eventId4 = StoryManager.HimariStoryModel.EventId;
			settingByEvent = CharacterSettingManager.GetSettingByEvent(eventId4);
			if (settingByEvent != null)
			{
				List<PPCharacterPositionSettingModel> list5 = settingByEvent.TryGetPositionSettingModelByActorId(actorId);
				if (list5 != null)
				{
					list.AddRange(list5);
				}
			}
			return list;
		}

		public List<PPCharacterPositionSettingModel> GetCurrentEventProtagonistPositionSettingModels()
		{
			return GetCurrentEventCharacterSettingModelsByActorId("Protagonist");
		}

		private void UpdateSceneCharacter(PPCharacterSettingModel characterSettingModel, PPWeekday weekday, PPTimeOfDay timeOfDay)
		{
			characterSettingModel.WeekdaySettingsDic.TryGetValue(weekday, out var value);
			if (value != null)
			{
				value.TimeOfDaySettingsDic.TryGetValue(timeOfDay, out var value2);
				if (value2 != null)
				{
					InteractableManager.UpdateCharacterSetting(value2);
				}
			}
		}

		public void StartDialogue(string dialogueId, PPSimpleEvent onComplete = null)
		{
			InteractableManager.SetDialogueStarted(started: true);
			if (onComplete != null)
			{
				m_OnSpecificDialogueComplete = onComplete;
			}
			if (!m_DialogueService.IsDialogueRunning())
			{
				m_RunningDialogueId = dialogueId;
			}
			OnDialogueStarted?.Invoke(dialogueId);
			m_DialogueService.StartDialogue(dialogueId);
		}

		public void TriggerStoryByDialogueId(string dialogueId)
		{
			PPStoryModel pPStoryModel = StoryManager.TryGetStoryModelByDialogueId(dialogueId);
			if (pPStoryModel != null)
			{
				TriggerStoryByModel(pPStoryModel);
			}
		}

		public void TriggerStoryByEventId(string eventId, PPSimpleEvent onComplete = null)
		{
			if (string.IsNullOrEmpty(eventId))
			{
				onComplete?.Invoke();
				return;
			}
			StoryManager.UpdateCurrentStoryModelByEventId(eventId);
			if (onComplete != null)
			{
				m_OnSpecificDialogueComplete = (PPSimpleEvent)Delegate.Combine(m_OnSpecificDialogueComplete, onComplete);
			}
			if (!m_DialogueService.IsDialogueRunning())
			{
				PPSimpleEvent onSpecificDialogueComplete = m_OnSpecificDialogueComplete;
				m_OnSpecificDialogueComplete = null;
				onSpecificDialogueComplete?.Invoke();
			}
		}

		public bool TriggerStoryByTriggerId(string triggerId, PPSimpleEvent onComplete = null)
		{
			PPStoryModel pPStoryModel = StoryManager.TryGetStoryModelByTriggerId(triggerId);
			if (pPStoryModel == null)
			{
				onComplete?.Invoke();
				return false;
			}
			TriggerStoryByModel(pPStoryModel, onComplete);
			return true;
		}

		public void PlaySkillShopStory(DialogueTree story)
		{
			m_PendingSkillShopStories.Enqueue(story);
			TryPlayPendingSkillShopStory();
		}

		private void TryPlayPendingSkillShopStory()
		{
			while (!IsStoryPlaying && m_PendingSkillShopStories.Count > 0)
			{
				DialogueTree dialogueTree = m_PendingSkillShopStories.Dequeue();
				m_ObjectResolver.Resolve<DialogueTreeProvider_NodeCanvas>().RegisterReferencedTree(dialogueTree);
				PPStoryModel pPStoryModel = StoryManager.TryGetStoryModelByDialogueId(dialogueTree.name);
				if (pPStoryModel != null)
				{
					TriggerStoryByModel(pPStoryModel);
					continue;
				}
				StoryManager.UpdateCurrentTriggerStoryModel(null);
				StartDialogue(dialogueTree.name);
			}
		}

		public void TriggerStoryByModel(PPStoryModel storyModel, PPSimpleEvent onComplete = null)
		{
			if (storyModel == null)
			{
				onComplete?.Invoke();
				return;
			}
			PrepareStageForStory(storyModel);
			StoryManager.UpdateCurrentTriggerStoryModel(storyModel);
			StartDialogue(storyModel.GetStoryId(), onComplete);
		}

		private void PrepareStageForStory(PPStoryModel storyModel)
		{
			if (!IsMonitorActive || (storyModel.NeedModel != null && storyModel.NeedModel.IsMonitor) || MonitorManager == null)
			{
				return;
			}
			switch (MonitorManager.CurrentViewMode)
			{
			case MonitorViewMode.System:
				MonitorManager.ExitMonitorMode();
				PPPage.Instance.HideCurrentPage();
				break;
			case MonitorViewMode.Single:
			{
				PPMonitorSingleView pPMonitorSingleView = PPPage.Instance.CurrentPage as PPMonitorSingleView;
				if (pPMonitorSingleView != null)
				{
					pPMonitorSingleView.ForceClose();
				}
				else
				{
					MonitorManager.ExitMonitorMode();
				}
				break;
			}
			}
		}

		private void HandleDialogueNotFound(string dialogueId)
		{
			m_NotFoundDialogueId = dialogueId;
			PPLog.Error("[Story] 找不到對話樹 : " + dialogueId + "，這段劇情會被跳過，且不會發條件、不會推進 event。請確認劇情表的 story_id 與對話樹資產名稱是否一致");
		}

		public void HandleDialogueEnd(string dialogueId)
		{
			HandleDialogueEndInternal(dialogueId);
			SaveLoadManager?.HandleDialogueEnded();
			TryPlayPendingSkillShopStory();
		}

		private void HandleDialogueEndInternal(string dialogueId)
		{
			bool flag = !string.IsNullOrEmpty(m_NotFoundDialogueId) && m_NotFoundDialogueId == dialogueId;
			m_NotFoundDialogueId = null;
			m_RunningDialogueId = null;
			EndStorySkip(closeTransition: true);
			AudioManager?.StopVoice();
			PPStoryModel currentTriggerStoryModel = StoryManager.CurrentTriggerStoryModel;
			InteractableManager.SetDialogueStarted(started: false);
			OnDialogueComplete?.Invoke();
			PPStoryModel pPStoryModel = ((currentTriggerStoryModel != null && currentTriggerStoryModel.GetStoryId(triggerTimesPlus: false) == dialogueId) ? currentTriggerStoryModel : StoryManager.TryGetStoryModelByDialogueId(dialogueId));
			if (pPStoryModel != null && !flag)
			{
				if (pPStoryModel.NeedModel.IsMonitor)
				{
					MonitorManager.RedDot.MarkStorySeen(pPStoryModel.GetStoryId(triggerTimesPlus: false));
				}
				List<string> nextConditionIds = pPStoryModel.NextConditionIds;
				if (nextConditionIds != null && nextConditionIds.Count > 0)
				{
					foreach (string item in nextConditionIds)
					{
						StoryManager.AddCompletedConditionId(item);
					}
				}
			}
			if (m_OnSpecificDialogueComplete != null)
			{
				PPSimpleEvent onSpecificDialogueComplete = m_OnSpecificDialogueComplete;
				m_OnSpecificDialogueComplete = null;
				onSpecificDialogueComplete();
			}
			if (currentTriggerStoryModel != null && !(currentTriggerStoryModel.GetStoryId(triggerTimesPlus: false) != dialogueId))
			{
				if (flag)
				{
					PPLog.Warning("[Story] " + dialogueId + " 缺少對話樹，不推進到 next event : " + currentTriggerStoryModel.NextEventId);
				}
				else
				{
					TriggerStoryByEventId(currentTriggerStoryModel.NextEventId);
				}
			}
		}

		public void HandleDialogueStop(string dialogueId)
		{
			AudioManager?.StopVoice();
			m_RunningDialogueId = null;
			EndStorySkip(closeTransition: true);
		}

		public void SkipCurrentStory()
		{
			if (!CanSkipCurrentStory)
			{
				return;
			}
			PPStorySkipFilter filter = null;
			filter = new PPStorySkipFilter(m_RunningDialogueId, () =>
			{
				if (m_StorySkipFilter == filter)
				{
					AudioManager?.StopVoice();
					EndStorySkip(closeTransition: true);
				}
			});
			m_StorySkipFilter = filter;
			filter.Install();
			Singleton<PPTransitionView>.Instance.Open(() =>
			{
				if (m_StorySkipFilter == filter)
				{
					filter.TryEndCurrentNode();
				}
			});
		}

		private void EndStorySkip(bool closeTransition)
		{
			if (m_StorySkipFilter != null)
			{
				m_StorySkipFilter.Uninstall();
				m_StorySkipFilter = null;
				if (Singleton<PPCharacterCGView>.Instance != null && Singleton<PPCharacterCGView>.Instance.IsShowing)
				{
					Singleton<PPNodeAction>.Instance.HideCGView();
				}
				if (closeTransition && Singleton<PPTransitionView>.Instance != null)
				{
					Singleton<PPTransitionView>.Instance.Close(null);
				}
			}
		}

		public void GoToMainMenu()
		{
			PrepareLeaveGameplay();
			_sceneBuilder.LoadAndBuildAsync(_sceneService.GetSingleSceneName(SceneType.MainMenu)).Forget();
		}

		public void GoToGallery()
		{
			if (!_sceneBuilder.IsLoadAndBuilding)
			{
				PrepareLeaveGameplay();
				_sceneBuilder.LoadAndBuildAsync(_sceneService.GetSingleSceneName(SceneType.Gallery)).Forget();
			}
		}

		private void PrepareLeaveGameplay()
		{
			SaveLoadManager?.FlushPendingAutoSave();
			BgmManager?.Suspend();
			AmbienceManager?.Suspend();
			AudioManager?.StopAllLoops(0.5f);
			AudioManager?.StopVoice();
		}

		public void ReloadGameplayScene()
		{
			if (CanReloadGameplayScene)
			{
				_sceneBuilder.LoadAndBuildAsync("1F_Hall").Forget();
			}
		}

		public void SetMonitorModeActive(bool isActive)
		{
			m_IsMonitorActive = isActive;
			PPPage.Instance.SetBlockRaycast(!isActive);
			InteractableManager.SetMonitorActive(isActive);
			OnMonitorModeChanged?.Invoke();
		}
	}
}
