using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.SaveSystem;
using LuXuan.SaveSystem.Newtonsoft;
using PeepingHG2.Event;
using PeepingHG2.Messenger;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPSaveLoadManager : IDisposable
	{
		public const byte AutoSaveSlot = 0;

		public const byte RestorePointSlot = byte.MaxValue;

		public const byte SnapshotScratchSlot = 254;

		private readonly PPMainApplication m_MainApplication;

		private readonly SaveService_Game m_SaveService;

		private CancellationTokenSource _autoSaveCts;

		private const int AUTO_SAVE_DELAY_MS = 3000;

		private bool m_IsAutoSaveLocked;

		private bool m_IsSaveSuspended;

		private bool m_IsAutoSavePending;

		private string m_RestorePointJson;

		private readonly PPDataEvent<PPMsgUnit> m_OnPlayerOptionSelected;

		public bool IsAutoSaveLocked => m_IsAutoSaveLocked;

		public bool CanSaveNow
		{
			get
			{
				if (!m_IsAutoSaveLocked && !m_IsSaveSuspended)
				{
					return !m_MainApplication.IsDialogueRunning;
				}
				return false;
			}
		}

		public bool HasSeenOpeningCinematic => m_SaveService.GetRecordData()?.HasSeenOpeningCinematic ?? false;

		public PPSaveLoadManager(PPMainApplication mainApplication, SaveService_Game saveService)
		{
			m_MainApplication = mainApplication;
			m_SaveService = saveService;
			m_OnPlayerOptionSelected = (PPMsgUnit _) =>
			{
				RequestAutoSave();
			};
		}

		public void Init()
		{
			m_IsAutoSaveLocked = false;
			m_IsSaveSuspended = false;
			CancelAutoSave();
			m_RestorePointJson = null;
			UnsubscribeEvents();
			SubscribeEvents();
		}

		public void Dispose()
		{
			CancelAutoSave();
			UnsubscribeEvents();
		}

		private void SubscribeEvents()
		{
			m_MainApplication.OnDialogueStarted += HandleDialogueStarted;
			m_MainApplication.GameTimeManager.OnTimeOfDayChanged += RequestAutoSave;
			m_MainApplication.GameTimeManager.OnWeekdayChanged += RequestAutoSave;
			m_MainApplication.StoryManager.OnEventIdChanged += RequestAutoSave;
			m_MainApplication.StoryManager.OnConditionIdChanged += RequestAutoSave;
			m_MainApplication.GameManager.GameModel.OnLocationChanged += RequestAutoSave;
			m_MainApplication.TaskManager.OnTasksUpdated += RequestAutoSave;
			m_MainApplication.MessengerManager.OnPlayerOptionSelected += m_OnPlayerOptionSelected;
			m_MainApplication.MessengerManager.OnReadStatusUpdated += RequestAutoSave;
			m_MainApplication.KeywordManager.OnKeywordUpdated += RequestAutoSave;
			PPGameModel gameModel = m_MainApplication.GameManager.GameModel;
			gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Combine(gameModel.OnGoldChanged, new PPSimpleEvent(RequestAutoSave));
			m_MainApplication.GameManager.OnItemListUpdated += RequestAutoSave;
			m_MainApplication.GameManager.OnBagItemListUpdated += RequestAutoSave;
			PPMessengerProfileModel userProfileModel = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel.OnDisplayedNameChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel.OnDisplayedNameChanged, new PPSimpleEvent(RequestAutoSave));
			PPMessengerProfileModel userProfileModel2 = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel2.OnStatusMessageChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel2.OnStatusMessageChanged, new PPSimpleEvent(RequestAutoSave));
			PPMessengerProfileModel userProfileModel3 = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel3.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Combine(userProfileModel3.OnPortraitIdChanged, new PPSimpleEvent(RequestAutoSave));
			m_MainApplication.XManager.OnPostLikeUpdated += RequestAutoSave;
			m_MainApplication.XManager.OnFollowUpdated += RequestAutoSave;
			m_MainApplication.MonitorManager.OnMonitorSetup += RequestAutoSave;
			m_MainApplication.MagneticManager.OnMagneticDataChanged += RequestAutoSave;
			m_MainApplication.ManualManager.OnManualUnlockUpdated += RequestAutoSave;
			m_MainApplication.ManualManager.OnManualReadUpdated += RequestAutoSave;
			m_MainApplication.SkillManager.OnLearnedSkillsUpdated += RequestAutoSave;
			PPInteractableManager interactableManager = m_MainApplication.InteractableManager;
			interactableManager.OnWaypointTokenRemoved = (PPSimpleEvent)Delegate.Combine(interactableManager.OnWaypointTokenRemoved, new PPSimpleEvent(RequestAutoSave));
			PPInteractableManager interactableManager2 = m_MainApplication.InteractableManager;
			interactableManager2.OnInstallableUpdated = (PPSimpleEvent)Delegate.Combine(interactableManager2.OnInstallableUpdated, new PPSimpleEvent(RequestAutoSave));
		}

		private void UnsubscribeEvents()
		{
			m_MainApplication.OnDialogueStarted -= HandleDialogueStarted;
			m_MainApplication.GameTimeManager.OnTimeOfDayChanged -= RequestAutoSave;
			m_MainApplication.GameTimeManager.OnWeekdayChanged -= RequestAutoSave;
			m_MainApplication.StoryManager.OnEventIdChanged -= RequestAutoSave;
			m_MainApplication.StoryManager.OnConditionIdChanged -= RequestAutoSave;
			m_MainApplication.GameManager.GameModel.OnLocationChanged -= RequestAutoSave;
			m_MainApplication.TaskManager.OnTasksUpdated -= RequestAutoSave;
			m_MainApplication.MessengerManager.OnPlayerOptionSelected -= m_OnPlayerOptionSelected;
			m_MainApplication.MessengerManager.OnReadStatusUpdated -= RequestAutoSave;
			m_MainApplication.KeywordManager.OnKeywordUpdated -= RequestAutoSave;
			PPGameModel gameModel = m_MainApplication.GameManager.GameModel;
			gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Remove(gameModel.OnGoldChanged, new PPSimpleEvent(RequestAutoSave));
			m_MainApplication.GameManager.OnItemListUpdated -= RequestAutoSave;
			m_MainApplication.GameManager.OnBagItemListUpdated -= RequestAutoSave;
			PPMessengerProfileModel userProfileModel = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel.OnDisplayedNameChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel.OnDisplayedNameChanged, new PPSimpleEvent(RequestAutoSave));
			PPMessengerProfileModel userProfileModel2 = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel2.OnStatusMessageChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel2.OnStatusMessageChanged, new PPSimpleEvent(RequestAutoSave));
			PPMessengerProfileModel userProfileModel3 = m_MainApplication.MessengerManager.UserProfileModel;
			userProfileModel3.OnPortraitIdChanged = (PPSimpleEvent)Delegate.Remove(userProfileModel3.OnPortraitIdChanged, new PPSimpleEvent(RequestAutoSave));
			m_MainApplication.XManager.OnPostLikeUpdated -= RequestAutoSave;
			m_MainApplication.XManager.OnFollowUpdated -= RequestAutoSave;
			m_MainApplication.MonitorManager.OnMonitorSetup -= RequestAutoSave;
			m_MainApplication.MagneticManager.OnMagneticDataChanged -= RequestAutoSave;
			m_MainApplication.ManualManager.OnManualUnlockUpdated -= RequestAutoSave;
			m_MainApplication.ManualManager.OnManualReadUpdated -= RequestAutoSave;
			m_MainApplication.SkillManager.OnLearnedSkillsUpdated -= RequestAutoSave;
			PPInteractableManager interactableManager = m_MainApplication.InteractableManager;
			interactableManager.OnWaypointTokenRemoved = (PPSimpleEvent)Delegate.Remove(interactableManager.OnWaypointTokenRemoved, new PPSimpleEvent(RequestAutoSave));
			PPInteractableManager interactableManager2 = m_MainApplication.InteractableManager;
			interactableManager2.OnInstallableUpdated = (PPSimpleEvent)Delegate.Remove(interactableManager2.OnInstallableUpdated, new PPSimpleEvent(RequestAutoSave));
		}

		private void HandleDialogueStarted(string dialogueId)
		{
			if (m_MainApplication.IsDialogueRunning)
			{
				return;
			}
			CancelAutoSave();
			if (m_IsAutoSaveLocked || m_IsSaveSuspended)
			{
				return;
			}
			PPStoryModel currentTriggerStoryModel = m_MainApplication.StoryManager.CurrentTriggerStoryModel;
			if (currentTriggerStoryModel != null && currentTriggerStoryModel.GetStoryId(triggerTimesPlus: false) == dialogueId && IsLocationOrTimeTrigger(currentTriggerStoryModel.TriggerId))
			{
				return;
			}
			try
			{
				Save(0);
			}
			catch (Exception arg)
			{
				PPLog.Error($"[PPSaveLoadManager] 對話 [{dialogueId}] 開演前的自動存檔失敗，略過這次快照。\n{arg}");
			}
		}

		public static bool IsLocationOrTimeTrigger(string triggerId)
		{
			if (string.IsNullOrEmpty(triggerId))
			{
				return false;
			}
			if (triggerId == "AdvancedTime" || triggerId == "AdvancedDay")
			{
				return true;
			}
			if (char.IsDigit(triggerId[0]))
			{
				return false;
			}
			PPLocationType result;
			return Enum.TryParse<PPLocationType>(triggerId, out result);
		}

		public void HandleDialogueEnded()
		{
			if (!m_MainApplication.IsDialogueRunning)
			{
				RequestAutoSave();
			}
		}

		public void SetSaveSuspended(bool isSuspended)
		{
			m_IsSaveSuspended = isSuspended;
			if (isSuspended)
			{
				CancelAutoSave();
			}
		}

		public void RequestAutoSave()
		{
			if (CanSaveNow)
			{
				CancelAutoSave();
				_autoSaveCts = new CancellationTokenSource();
				m_IsAutoSavePending = true;
				AutoSaveAsync(_autoSaveCts.Token).Forget();
			}
		}

		private void CancelAutoSave()
		{
			m_IsAutoSavePending = false;
			if (_autoSaveCts != null)
			{
				_autoSaveCts.Cancel();
				_autoSaveCts.Dispose();
				_autoSaveCts = null;
			}
		}

		public void FlushPendingAutoSave()
		{
			if (!m_IsAutoSavePending)
			{
				return;
			}
			CancelAutoSave();
			if (!CanSaveNow)
			{
				return;
			}
			try
			{
				Save(0);
			}
			catch (Exception arg)
			{
				PPLog.Error($"[PPSaveLoadManager] 離開遊戲場景前補存自動存檔失敗。\n{arg}");
			}
		}

		private async UniTaskVoid AutoSaveAsync(CancellationToken token)
		{
			try
			{
				await UniTask.Delay(3000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				m_IsAutoSavePending = false;
				if (CanSaveNow)
				{
					Save(0);
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		public SaveResult Save(byte slotNumber)
		{
			SavedRecordData_Game recordData = m_SaveService.GetRecordData();
			PPGameModel gameModel = m_MainApplication.GameManager.GameModel;
			recordData.PlayerName = gameModel.PlayerName;
			recordData.Gold = gameModel.Gold;
			recordData.WorkPerformance = gameModel.WorkPerformance;
			recordData.WorkState = (int)gameModel.WorkState;
			recordData.CurrentLocationType = (int)gameModel.CurrentLocationType;
			if (recordData.VisitedLocationNames == null)
			{
				recordData.VisitedLocationNames = new List<string>();
			}
			recordData.VisitedLocationNames.Clear();
			foreach (PPLocationType visitedLocation in gameModel.VisitedLocations)
			{
				recordData.VisitedLocationNames.Add(visitedLocation.ToString());
			}
			Vector3 playerPosition = m_MainApplication.InteractableManager.GetPlayerPosition();
			recordData.PlayerPositionX = playerPosition.x;
			recordData.PlayerPositionY = playerPosition.y;
			recordData.PlayerPositionZ = playerPosition.z;
			PPGameTimeModel gameTime = m_MainApplication.GameTimeManager.GameTime;
			recordData.WeekDay = (int)gameTime.WeekDay;
			recordData.TimeOfDay = (int)gameTime.TimeOfDay;
			PPStoryManager storyManager = m_MainApplication.StoryManager;
			recordData.CurrentEventId = storyManager.MainStoryModel.EventId;
			recordData.CurrentIoriEventId = storyManager.IoriStoryModel.EventId;
			recordData.CurrentRinEventId = storyManager.RinStoryModel.EventId;
			recordData.CurrentHimariEventId = storyManager.HimariStoryModel.EventId;
			recordData.CompletedEventIds = storyManager.CompletedEventIdDic.Keys.ToList();
			recordData.CompleteConditionIds = storyManager.CompleteConditionIdDic.Keys.Where((string id) => !storyManager.IsUnsavedConditionId(id)).ToList();
			recordData.RevealedHintCounts = new Dictionary<string, int>(storyManager.RevealedHintCounts);
			recordData.AcquiredKeywords.Clear();
			foreach (KeyValuePair<string, List<PPKeywordModel>> item in m_MainApplication.KeywordManager.AcquiredKeywordDic)
			{
				recordData.AcquiredKeywords.Add(new SavedKeywordData
				{
					KeywordId = item.Key,
					IsNew = item.Value.Any((PPKeywordModel entry) => entry.IsNew),
					Entries = item.Value.ConvertAll((PPKeywordModel entry) => new SavedKeywordEntryData
					{
						CharacterId = entry.KeyGroup.CharacterKeyword.CharacterId,
						KeyGroupType = entry.KeyGroup.KeyGroupType,
						IsNew = entry.IsNew
					})
				});
			}
			recordData.ShameValue = m_MainApplication.KeywordManager.ShameValue;
			recordData.IsShameValueUnlocked = m_MainApplication.KeywordManager.IsShameValueUnlocked;
			recordData.IsShameValueNew = m_MainApplication.KeywordManager.IsShameValueNew;
			recordData.NewHornyValueActorIds = new List<string>(m_MainApplication.KeywordManager.NewHornyValueActorIds);
			recordData.CompletedTaskIds = m_MainApplication.TaskManager.GetCompletedTaskKeysForSave();
			recordData.CurrentDailyTaskIds = m_MainApplication.TaskManager.GetCurrentDailyTaskKeysForSave();
			recordData.PriorityDailyTaskIds = m_MainApplication.TaskManager.GetPriorityDailyTaskKeysForSave();
			recordData.ReadTaskIds = m_MainApplication.TaskManager.GetReadTaskKeysForSave();
			recordData.LikedPostsByTimeline = m_MainApplication.XManager.GetLikedPostsByTimeline();
			recordData.FollowedCharacterIds = m_MainApplication.XManager.GetFollowedCharacters();
			recordData.SubscribedWebpageIds = m_MainApplication.XManager.GetSubscribedWebpageIds();
			recordData.LikedWebpagePostIds = m_MainApplication.XManager.GetLikedWebpagePostIds();
			recordData.Inventory.BagItemIds.Clear();
			recordData.Inventory.BagItemCounts.Clear();
			foreach (KeyValuePair<string, PPBagItemModel> item2 in m_MainApplication.GameManager.BagItemDic)
			{
				recordData.Inventory.BagItemIds.Add(item2.Key);
				recordData.Inventory.BagItemCounts.Add(item2.Value.Number);
			}
			recordData.Inventory.SoldItemIds.Clear();
			recordData.Inventory.SoldItemCounts.Clear();
			foreach (PPItemModel item3 in m_MainApplication.GameManager.ItemList)
			{
				if (item3.SoldNumber > 0)
				{
					recordData.Inventory.SoldItemIds.Add(item3.ItemId);
					recordData.Inventory.SoldItemCounts.Add(item3.SoldNumber);
				}
			}
			PPMessengerManager messengerManager = m_MainApplication.MessengerManager;
			recordData.Messenger.DisplayName = messengerManager.UserProfileModel.DisplayName;
			recordData.Messenger.StatusMessage = messengerManager.UserProfileModel.StatusMessage;
			recordData.Messenger.PortraitId = messengerManager.UserProfileModel.PortraitId;
			recordData.Messenger.Chats.Clear();
			foreach (PPChatModel value in messengerManager.MessengerModel.ChatModels.Values)
			{
				recordData.Messenger.Chats.Add(new SavedChatData
				{
					GroupName = value.GroupName,
					ReadIndex = value.ReadIndex,
					IgnoredOptionKeys = value.IgnoredOptionKeys.ToList(),
					DeletedMessageKeys = value.DeletedMessageKeys.ToList(),
					SegmentUnlockOrder = value.SegmentUnlockOrder.ToList()
				});
			}
			recordData.Messenger.ChatNames.Clear();
			recordData.Messenger.SelectedOptionKeys.Clear();
			foreach (KeyValuePair<string, List<string>> item4 in messengerManager.SelectedOptionKeysByChat)
			{
				recordData.Messenger.ChatNames.Add(item4.Key);
				recordData.Messenger.SelectedOptionKeys.Add(new List<string>(item4.Value));
			}
			recordData.Monitors.Clear();
			foreach (KeyValuePair<string, bool> saveDatum in m_MainApplication.MonitorManager.GetSaveData())
			{
				recordData.Monitors.Add(new SavedMonitorData
				{
					MonitorId = saveDatum.Key,
					HasSetUp = saveDatum.Value
				});
			}
			recordData.SeenMonitorStoryIds = m_MainApplication.MonitorManager.RedDot.GetSaveData();
			recordData.WatchedPetCameraVideoIds = m_MainApplication.PetCameraManager.GetWatchedIds();
			recordData.Magnetics.Clear();
			foreach (PPMagneticModel allMagnet in m_MainApplication.MagneticManager.GetAllMagnets())
			{
				recordData.Magnetics.Add(new SavedMagneticData
				{
					Id = allMagnet.ID,
					WeekDay = (int)allMagnet.WeekDay,
					TimeOfDay = (int)allMagnet.TimeOfDay,
					PositionX = allMagnet.Position.x,
					PositionY = allMagnet.Position.y,
					PositionZ = allMagnet.Position.z,
					IsOutOfTimeslot = allMagnet.IsOutOfTimeslot,
					HasTriggeredDialogue = allMagnet.HasTriggeredDialogue,
					HasHomePosition = allMagnet.HasHomePosition,
					HomeX = allMagnet.HomePosition.x,
					HomeY = allMagnet.HomePosition.y
				});
			}
			recordData.UnlockedManualIds.Clear();
			foreach (string unlockedId in m_MainApplication.ManualManager.GetUnlockedIds())
			{
				recordData.UnlockedManualIds.Add(unlockedId);
			}
			recordData.ReadManualIds.Clear();
			foreach (string readId in m_MainApplication.ManualManager.GetReadIds())
			{
				recordData.ReadManualIds.Add(readId);
			}
			recordData.LearnedSkillIds = m_MainApplication.SkillManager.LearnedSkillIds.ToList();
			recordData.InstalledObjectIds.Clear();
			foreach (string installedObjectId in m_MainApplication.InteractableManager.GetInstalledObjectIds())
			{
				recordData.InstalledObjectIds.Add(installedObjectId);
			}
			recordData.CollectedPlantIds = m_MainApplication.GameManager.CollectedPlantIds.ToList();
			recordData.ClozeCompletedSentenceKeys = PPClozeNoteProgress.GetCompletedSentenceKeys();
			recordData.ClozeBlankAnswers = PPClozeNoteProgress.GetBlankAnswers();
			recordData.CharacterHornyValues = new Dictionary<string, int>(gameModel.CharacterHornyValues);
			PPUnderwearModel underwearModel = m_MainApplication.GameManager.UnderwearModel;
			recordData.IoriUnderwearCount = underwearModel.IoriGetCount;
			recordData.RinUnderwearCount = underwearModel.RinGetCount;
			recordData.HimariUnderwearCount = underwearModel.HimariGetCount;
			recordData.CollectedUnderwearIds = underwearModel.CollectedIds.ToList();
			recordData.PendingUnderwearIds = underwearModel.PendingIds.ToList();
			SaveResult saveResult = m_SaveService.Save(slotNumber);
			if (saveResult != SaveResult.Success)
			{
				PPLog.Error($"[PPSaveLoadManager] 存檔失敗（槽位 {slotNumber}，{saveResult}）。磁碟上的這一格維持上一次成功的內容。");
			}
			return saveResult;
		}

		public void MarkOpeningCinematicSeen()
		{
			SavedRecordData_Game recordData = m_SaveService.GetRecordData();
			if (recordData != null && !recordData.HasSeenOpeningCinematic)
			{
				recordData.HasSeenOpeningCinematic = true;
				Save(0);
			}
		}

		public SavedRecordData_Game GetLoadedData()
		{
			SavedRecordData_Game recordData = m_SaveService.GetRecordData();
			if (recordData == null || string.IsNullOrEmpty(recordData.PlayerName))
			{
				return null;
			}
			return recordData;
		}

		public Dictionary<int, SavedRecordData_Game> GetAllSaveData()
		{
			Dictionary<int, SavedRecordData_Game> dictionary = new Dictionary<int, SavedRecordData_Game>();
			for (byte b = 0; b < m_SaveService.MaxSaveFiles; b++)
			{
				if (m_SaveService.HasData(b))
				{
					var (loadResult, savedRecordData_Game) = m_SaveService.LoadRecordData(b);
					if (loadResult == LoadResult.Success && savedRecordData_Game != null)
					{
						dictionary.Add(b, savedRecordData_Game);
					}
				}
			}
			return dictionary;
		}

		public void DeleteSave(int slotNumber)
		{
			m_SaveService.Delete((byte)slotNumber, clearCurrentRecordData: false);
		}

		public void SetAutoSaveLocked(bool isLocked)
		{
			m_IsAutoSaveLocked = isLocked;
		}

		public void CaptureRestorePoint()
		{
			m_RestorePointJson = new SavedDataSerializer_NewtonJson().Serialize(m_SaveService.GetRecordData());
			m_SaveService.Delete(byte.MaxValue, clearCurrentRecordData: false);
		}

		public void LoadRestorePoint()
		{
			SavedRecordData_Game savedRecordData_Game = null;
			if (!string.IsNullOrEmpty(m_RestorePointJson))
			{
				try
				{
					savedRecordData_Game = new SavedDataSerializer_NewtonJson().Deserialize<SavedRecordData_Game>(m_RestorePointJson);
				}
				catch (Exception arg)
				{
					PPLog.Error($"[PPSaveLoadManager] 還原點快照無法解析，改用自動存檔槽倒帶。\n{arg}");
				}
			}
			else
			{
				PPLog.Error("[PPSaveLoadManager] 沒有限時任務的還原點快照，改用自動存檔槽倒帶。");
			}
			if (savedRecordData_Game == null)
			{
				var (loadResult, savedRecordData_Game2) = m_SaveService.LoadRecordData(0);
				if (loadResult == LoadResult.Success)
				{
					savedRecordData_Game = savedRecordData_Game2;
				}
				else
				{
					PPLog.Error($"[PPSaveLoadManager] 自動存檔槽也讀取失敗（{loadResult}），改用記憶體中目前的 record data 倒帶。");
				}
			}
			if (savedRecordData_Game != null)
			{
				m_SaveService.LoadFromCache(0, savedRecordData_Game);
			}
			m_MainApplication.Reload();
		}

		public SavedRecordData_Game CaptureSnapshot()
		{
			Save(254);
			SavedRecordData_Game recordData = m_SaveService.GetRecordData();
			m_SaveService.Delete(254, clearCurrentRecordData: false);
			return recordData;
		}

		public void ApplySnapshot(SavedRecordData_Game data)
		{
			CancelAutoSave();
			m_SaveService.LoadFromCache(0, data);
		}
	}
}
