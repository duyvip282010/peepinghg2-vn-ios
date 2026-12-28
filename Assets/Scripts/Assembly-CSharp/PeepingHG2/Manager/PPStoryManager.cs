using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPStoryManager : PPMangerBase
	{
		private readonly HashSet<string> m_UnsavedConditionIds = new HashSet<string>();

		private Dictionary<string, List<PPHintSetting>> m_HintSettingsByActorId;

		private List<string> m_HintActorOrder;

		public Dictionary<string, string> m_UnderwearWangDescs;

		private HashSet<string> m_HintReplacedItemIds;

		private const string HintAnyConditionMarker = "OR";

		private const string HintNoneConditionMarker = "NOR";

		public PPCurrentStoryModel MainStoryModel { get; private set; }

		public PPCurrentStoryModel IoriStoryModel { get; private set; }

		public PPCurrentStoryModel RinStoryModel { get; private set; }

		public PPCurrentStoryModel HimariStoryModel { get; private set; }

		public Dictionary<string, string> CompletedEventIdDic { get; private set; }

		public Dictionary<string, string> CompleteConditionIdDic { get; private set; }

		public PPStoriesModel MainStoriesModel { get; private set; }

		public PPStoriesModel IoriStoriesModel { get; private set; }

		public PPStoriesModel RinStoriesModel { get; private set; }

		public PPStoriesModel HimariStoriesModel { get; private set; }

		public PPStoryModel CurrentTriggerStoryModel { get; private set; }

		public PPWorkStateMapEventModel WorkStateMapEventModel { get; private set; }

		public Dictionary<string, int> RevealedHintCounts { get; private set; }

		public event PPSimpleEvent OnStoryEventChanged;

		public event PPSimpleEvent OnEventIdChanged;

		public event PPSimpleEvent OnConditionIdChanged;

		public event PPStringEvent OnConditionIdChangedWithId;

		public static PPStoryManager Create(PPStoriesMeta mainStoriesMeta, PPStoriesMeta ioriStoriesMeta, PPStoriesMeta rinStoriesMeta, PPStoriesMeta himariStoriesMeta, PPWorkStateMapEventMeta workStateMapEventMeta, PPHintSettingsMeta hintSettingsMeta)
		{
			return new PPStoryManager(mainStoriesMeta, ioriStoriesMeta, rinStoriesMeta, himariStoriesMeta, workStateMapEventMeta, hintSettingsMeta);
		}

		private PPStoryManager(PPStoriesMeta mainStoriesMeta, PPStoriesMeta ioriStoriesMeta, PPStoriesMeta rinStoriesMeta, PPStoriesMeta himariStoriesMeta, PPWorkStateMapEventMeta workStateMapEventMeta, PPHintSettingsMeta hintSettingsMeta)
		{
			MainStoryModel = PPCurrentStoryModel.Create();
			MainStoriesModel = PPStoriesModel.Create(mainStoriesMeta);
			IoriStoryModel = PPCurrentStoryModel.Create();
			IoriStoriesModel = PPStoriesModel.Create(ioriStoriesMeta);
			RinStoryModel = PPCurrentStoryModel.Create();
			RinStoriesModel = PPStoriesModel.Create(rinStoriesMeta);
			HimariStoryModel = PPCurrentStoryModel.Create();
			HimariStoriesModel = PPStoriesModel.Create(himariStoriesMeta);
			CompletedEventIdDic = new Dictionary<string, string>();
			CompleteConditionIdDic = new Dictionary<string, string>();
			m_UnsavedConditionIds.Clear();
			WorkStateMapEventModel = PPWorkStateMapEventModel.Create(workStateMapEventMeta);
			CurrentTriggerStoryModel = null;
			m_HintSettingsByActorId = new Dictionary<string, List<PPHintSetting>>();
			m_HintActorOrder = new List<string>();
			RevealedHintCounts = new Dictionary<string, int>();
			if (hintSettingsMeta != null && hintSettingsMeta.HintSettings != null)
			{
				foreach (PPHintSetting hintSetting in hintSettingsMeta.HintSettings)
				{
					if (!m_HintSettingsByActorId.ContainsKey(hintSetting.ActorId))
					{
						m_HintSettingsByActorId[hintSetting.ActorId] = new List<PPHintSetting>();
						m_HintActorOrder.Add(hintSetting.ActorId);
					}
					m_HintSettingsByActorId[hintSetting.ActorId].Add(hintSetting);
				}
			}
			m_UnderwearWangDescs = new Dictionary<string, string>();
			m_HintReplacedItemIds = new HashSet<string>();
			if (!(hintSettingsMeta != null) || hintSettingsMeta.UnderwearWangDescs == null)
			{
				return;
			}
			foreach (PPUnderwearWangDesc underwearWangDesc in hintSettingsMeta.UnderwearWangDescs)
			{
				m_UnderwearWangDescs.Add(underwearWangDesc.ItemId, underwearWangDesc.Desc.name);
				if (underwearWangDesc.ReplaceHint)
				{
					m_HintReplacedItemIds.Add(underwearWangDesc.ItemId);
				}
			}
		}

		private void InitCurrentStoryModel()
		{
			UpdateCurrentStoryModelByEventId(Singleton<PPSceneFinder>.Instance.InitEventId);
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			if (data != null)
			{
				CompletedEventIdDic.Clear();
				foreach (string completedEventId in data.CompletedEventIds)
				{
					CompletedEventIdDic.Add(completedEventId, completedEventId);
				}
				CompleteConditionIdDic.Clear();
				m_UnsavedConditionIds.Clear();
				foreach (string completeConditionId in data.CompleteConditionIds)
				{
					CompleteConditionIdDic.Add(completeConditionId, completeConditionId);
				}
				RevealedHintCounts.Clear();
				if (data.RevealedHintCounts != null)
				{
					foreach (KeyValuePair<string, int> revealedHintCount in data.RevealedHintCounts)
					{
						RevealedHintCounts[revealedHintCount.Key] = revealedHintCount.Value;
					}
				}
				if (!string.IsNullOrEmpty(data.CurrentEventId))
				{
					UpdateMainStoryModelByEventId(data.CurrentEventId);
				}
				if (!string.IsNullOrEmpty(data.CurrentIoriEventId))
				{
					UpdateIoriStoryModelByEventId(data.CurrentIoriEventId);
				}
				if (!string.IsNullOrEmpty(data.CurrentRinEventId))
				{
					UpdateRinStoryModelByEventId(data.CurrentRinEventId);
				}
				if (!string.IsNullOrEmpty(data.CurrentHimariEventId))
				{
					UpdateHimariStoryModelByEventId(data.CurrentHimariEventId);
				}
			}
			else
			{
				SeedCompletedConditionIds(m_GameManager.GameModel.GetNextConditionIdsForState(PPWorkState.Trainee));
				InitCurrentStoryModel();
			}
			base.Reload(data, finish);
		}

		private void UpdateMainStoryModelByEventId(string eventId)
		{
			PPEventStoryModel pPEventStoryModel = TryGetEventStoryModel(MainStoriesModel, eventId);
			if (pPEventStoryModel != null)
			{
				MainStoryModel.UpdateModel(pPEventStoryModel);
			}
		}

		private void UpdateIoriStoryModelByEventId(string eventId)
		{
			PPEventStoryModel pPEventStoryModel = TryGetEventStoryModel(IoriStoriesModel, eventId);
			if (pPEventStoryModel != null)
			{
				IoriStoryModel.UpdateModel(pPEventStoryModel);
			}
		}

		private void UpdateRinStoryModelByEventId(string eventId)
		{
			PPEventStoryModel pPEventStoryModel = TryGetEventStoryModel(RinStoriesModel, eventId);
			if (pPEventStoryModel != null)
			{
				RinStoryModel.UpdateModel(pPEventStoryModel);
			}
		}

		private void UpdateHimariStoryModelByEventId(string eventId)
		{
			PPEventStoryModel pPEventStoryModel = TryGetEventStoryModel(HimariStoriesModel, eventId);
			if (pPEventStoryModel != null)
			{
				HimariStoryModel.UpdateModel(pPEventStoryModel);
			}
		}

		public void UpdateCurrentStoryModelByEventId(string eventId)
		{
			AddCompletedEventId(eventId);
			UpdateMainStoryModelByEventId(eventId);
			UpdateIoriStoryModelByEventId(eventId);
			UpdateRinStoryModelByEventId(eventId);
			UpdateHimariStoryModelByEventId(eventId);
			OnStoryEventChanged?.Invoke();
		}

		private PPEventStoryModel TryGetEventStoryModel(PPStoriesModel storiesModel, string eventId)
		{
			storiesModel.EventStoryDic.TryGetValue(eventId, out var value);
			return value;
		}

		private List<PPStoryModel> TryGetStoryModelsByTriggerId(string triggerId, bool verbose = true)
		{
			List<PPStoryModel> list = new List<PPStoryModel>();
			if (MainStoryModel.EventStoryModel != null)
			{
				MainStoryModel.EventStoryModel.StoryModels.TryGetValue(triggerId, out var value);
				if (value != null)
				{
					list.AddRange(value);
				}
			}
			if (IoriStoryModel.EventStoryModel != null)
			{
				IoriStoryModel.EventStoryModel.StoryModels.TryGetValue(triggerId, out var value2);
				if (value2 != null)
				{
					list.AddRange(value2);
				}
			}
			if (RinStoryModel.EventStoryModel != null)
			{
				RinStoryModel.EventStoryModel.StoryModels.TryGetValue(triggerId, out var value3);
				if (value3 != null)
				{
					list.AddRange(value3);
				}
			}
			if (HimariStoryModel.EventStoryModel != null)
			{
				HimariStoryModel.EventStoryModel.StoryModels.TryGetValue(triggerId, out var value4);
				if (value4 != null)
				{
					list.AddRange(value4);
				}
			}
			return list;
		}

		public List<PPStoryModel> GetStoryModelsByTriggerId(string triggerId)
		{
			return TryGetStoryModelsByTriggerId(triggerId, verbose: false);
		}

		public PPStoryModel TryGetStoryModelByTriggerId(string triggerId, bool verbose = true, PPStoryHypotheticalSlot slot = null)
		{
			List<PPStoryModel> list = TryGetStoryModelsByTriggerId(triggerId, verbose);
			if (list.Count == 0)
			{
				return null;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				PPStoryModel pPStoryModel = list[num];
				string storyId = pPStoryModel.GetStoryId(triggerTimesPlus: false);
				if (CanTriggerStory(pPStoryModel.NeedModel, triggerId, storyId, pPStoryModel.Id, verbose, null, slot))
				{
					return pPStoryModel;
				}
			}
			return null;
		}

		public void AddCompletedEventId(string eventId)
		{
			if (!CompletedEventIdDic.ContainsKey(eventId))
			{
				CompletedEventIdDic.Add(eventId, eventId);
				OnEventIdChanged?.Invoke();
			}
		}

		public bool HasCompletedEventId(string eventId)
		{
			return CompletedEventIdDic.ContainsKey(eventId);
		}

		public void SeedCompletedConditionIds(IEnumerable<string> conditionIds)
		{
			if (conditionIds == null)
			{
				return;
			}
			foreach (string conditionId in conditionIds)
			{
				if (!string.IsNullOrEmpty(conditionId) && !CompleteConditionIdDic.ContainsKey(conditionId))
				{
					CompleteConditionIdDic.Add(conditionId, conditionId);
				}
			}
		}

		public void AddCompletedConditionId(string conditionId)
		{
			if (!CompleteConditionIdDic.ContainsKey(conditionId))
			{
				CompleteConditionIdDic.Add(conditionId, conditionId);
				OnConditionIdChangedWithId?.Invoke(conditionId);
				OnConditionIdChanged?.Invoke();
			}
		}

		public void AddUnsavedConditionId(string conditionId)
		{
			if (!string.IsNullOrEmpty(conditionId) && !CompleteConditionIdDic.ContainsKey(conditionId))
			{
				m_UnsavedConditionIds.Add(conditionId);
				AddCompletedConditionId(conditionId);
			}
		}

		public bool IsUnsavedConditionId(string conditionId)
		{
			return m_UnsavedConditionIds.Contains(conditionId);
		}

		public void RemoveCompletedConditionId(string conditionId)
		{
			m_UnsavedConditionIds.Remove(conditionId);
			if (CompleteConditionIdDic.ContainsKey(conditionId))
			{
				CompleteConditionIdDic.Remove(conditionId);
				OnConditionIdChangedWithId?.Invoke(conditionId);
				OnConditionIdChanged?.Invoke();
			}
		}

		public bool AreAllConditionsMet(IEnumerable<string> conditionIds)
		{
			if (conditionIds == null)
			{
				return true;
			}
			if (conditionIds.Any())
			{
				return conditionIds.All((string id) => HasCompletedConditionId(id));
			}
			return true;
		}

		public bool HasCompletedConditionId(string conditionId)
		{
			if (conditionId.StartsWith("item_"))
			{
				return Singleton<PPMainApplication>.Instance.GameManager.HasItemInBag(conditionId);
			}
			if (conditionId.StartsWith("work_"))
			{
				int num = int.Parse(conditionId.Substring(5));
				return (int)Singleton<PPMainApplication>.Instance.GameManager.GameModel.WorkState >= num;
			}
			if (conditionId.StartsWith("Key_"))
			{
				return Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(conditionId);
			}
			if (conditionId.StartsWith("Monitor_"))
			{
				return Singleton<PPMainApplication>.Instance.MonitorManager.GetMonitorSetupState(conditionId.Substring(8));
			}
			if (conditionId.StartsWith("Pos_", StringComparison.OrdinalIgnoreCase))
			{
				return Singleton<PPMainApplication>.Instance.InteractableManager.HasPosTag(conditionId);
			}
			return CompleteConditionIdDic.ContainsKey(conditionId);
		}

		public void RemoveScenarioConditions()
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> item in CompleteConditionIdDic)
			{
				if (item.Key.StartsWith("scenario_"))
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				RemoveCompletedConditionId(item2);
			}
		}

		public void RemoveWeeklyConditions()
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> item in CompleteConditionIdDic)
			{
				if (item.Key.StartsWith("weekly_"))
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				RemoveCompletedConditionId(item2);
			}
		}

		public bool CanTriggerStory(PPStoryNeedModel needModel, string triggerId, string storyId = "", int storyRowId = -1, bool verbose = true, List<string> mismatchReasons = null, PPStoryHypotheticalSlot slot = null)
		{
			string text = ((storyRowId >= 0) ? $"[Story] [{storyRowId}] {storyId} (trigger: {triggerId})" : ("[Story] " + storyId + " (trigger: " + triggerId + ")"));
			foreach (string eventId in needModel.EventIds)
			{
				if (!HasCompletedEventId(eventId))
				{
					mismatchReasons?.Add(text + " 不符: 缺少 EventId " + eventId);
					return false;
				}
			}
			foreach (string conditionId in needModel.ConditionIds)
			{
				if (!HasCompletedConditionId(conditionId))
				{
					mismatchReasons?.Add(text + " 不符: 缺少 ConditionId " + conditionId);
					return false;
				}
			}
			foreach (string itemId in needModel.ItemIds)
			{
				if (!Singleton<PPMainApplication>.Instance.GameManager.HasItemInBag(itemId))
				{
					mismatchReasons?.Add(text + " 不符: 缺少 ItemId " + itemId);
					return false;
				}
			}
			if (needModel.SkipConditions.Count > 0 && AreAllConditionsMet(needModel.SkipConditions))
			{
				mismatchReasons?.Add(text + " 不符: SkipConditions 全部滿足 [" + string.Join(", ", needModel.SkipConditions) + "]，跳過此劇情");
				return false;
			}
			if (needModel.SkipItemIds.Count > 0 && needModel.SkipItemIds.All((string id) => Singleton<PPMainApplication>.Instance.GameManager.HasItemInBag(id)))
			{
				mismatchReasons?.Add(text + " 不符: SkipItemIds 全部滿足 [" + string.Join(", ", needModel.SkipItemIds) + "]，跳過此劇情");
				return false;
			}
			if (needModel.HasWeekday)
			{
				PPWeekday pPWeekday = slot?.Weekday ?? Singleton<PPMainApplication>.Instance.GameTimeManager.GameTime.WeekDay;
				if (!needModel.Weekdays.Contains(pPWeekday))
				{
					mismatchReasons?.Add(string.Format("{0} 不符: 星期不對，需要 [{1}]，目前 {2}", text, string.Join(", ", needModel.Weekdays), pPWeekday));
					return false;
				}
			}
			if (needModel.HasTimeOfDay)
			{
				PPTimeOfDay pPTimeOfDay = slot?.TimeOfDay ?? Singleton<PPMainApplication>.Instance.GameTimeManager.GameTime.TimeOfDay;
				if (!needModel.TimeOfDays.Contains(pPTimeOfDay))
				{
					mismatchReasons?.Add(string.Format("{0} 不符: 時段不對，需要 [{1}]，目前 {2}", text, string.Join(", ", needModel.TimeOfDays), pPTimeOfDay));
					return false;
				}
			}
			PPCharacterSlotPlacement placement = default;
			bool flag = slot?.TryGetPlacement(triggerId, out placement) ?? false;
			if (flag && !placement.IsShow)
			{
				mismatchReasons?.Add($"{text} 不符: 假設時段 {slot.Weekday}/{slot.TimeOfDay} 角色不在場");
				return false;
			}
			if (needModel.HasLocationType)
			{
				if (flag)
				{
					if (placement.LocationType != needModel.LocationType)
					{
						mismatchReasons?.Add($"{text} 不符: 假設時段地點不對，需要 {needModel.LocationType}，擺位為 {placement.LocationType}");
						return false;
					}
				}
				else if (triggerId == "AdvancedTime" || triggerId == "AdvancedDay")
				{
					PPLocationType currentLocationType = Singleton<PPMainApplication>.Instance.GameManager.GameModel.CurrentLocationType;
					if (currentLocationType != needModel.LocationType)
					{
						mismatchReasons?.Add($"{text} 不符: 地點不對，需要 {needModel.LocationType}，目前 {currentLocationType}");
						return false;
					}
				}
				else
				{
					PPInteractableObjModel interactableObjModel = Singleton<PPMainApplication>.Instance.InteractableManager.GetInteractableObjModel(triggerId);
					if (interactableObjModel == null)
					{
						mismatchReasons?.Add(text + " 不符: 找不到 triggerId 對應的 characterModel");
						return false;
					}
					if (interactableObjModel.LocationType != needModel.LocationType)
					{
						mismatchReasons?.Add($"{text} 不符: 地點不對，需要 {needModel.LocationType}，目前 {interactableObjModel.LocationType}");
						return false;
					}
				}
			}
			if (needModel.IsMonitor && slot == null && !Singleton<PPMainApplication>.Instance.IsMonitorActive)
			{
				mismatchReasons?.Add(text + " 不符: 監控未啟動");
				return false;
			}
			if (needModel.IsMonitor && needModel.MonitorIds.Count > 0)
			{
				PPMonitorManager monitorManager = Singleton<PPMainApplication>.Instance.MonitorManager;
				if (monitorManager != null && !needModel.MonitorIds.Any(monitorManager.IsMonitorInstalled))
				{
					mismatchReasons?.Add(text + " 不符: monitor_ids [" + string.Join(", ", needModel.MonitorIds) + "] 都還沒安裝");
					return false;
				}
			}
			Dictionary<string, List<PPKeywordModel>> acquiredKeywordDic = Singleton<PPMainApplication>.Instance.KeywordManager.AcquiredKeywordDic;
			foreach (string keyId in needModel.KeyIds)
			{
				if (!acquiredKeywordDic.ContainsKey(keyId))
				{
					mismatchReasons?.Add(text + " 不符: 缺少 KeyId " + keyId);
					return false;
				}
			}
			return true;
		}

		public PPStoryModel TryGetStoryModelByDialogueId(string dialogueId)
		{
			foreach (KeyValuePair<string, List<PPStoryModel>> storyModel in MainStoryModel.EventStoryModel.StoryModels)
			{
				foreach (PPStoryModel item in storyModel.Value)
				{
					if (item.GetStoryId(triggerTimesPlus: false) == dialogueId)
					{
						return item;
					}
				}
			}
			if (IoriStoryModel.EventStoryModel != null)
			{
				foreach (KeyValuePair<string, List<PPStoryModel>> storyModel2 in IoriStoryModel.EventStoryModel.StoryModels)
				{
					foreach (PPStoryModel item2 in storyModel2.Value)
					{
						if (item2.GetStoryId(triggerTimesPlus: false) == dialogueId)
						{
							return item2;
						}
					}
				}
			}
			if (RinStoryModel.EventStoryModel != null)
			{
				foreach (KeyValuePair<string, List<PPStoryModel>> storyModel3 in RinStoryModel.EventStoryModel.StoryModels)
				{
					foreach (PPStoryModel item3 in storyModel3.Value)
					{
						if (item3.GetStoryId(triggerTimesPlus: false) == dialogueId)
						{
							return item3;
						}
					}
				}
			}
			if (HimariStoryModel.EventStoryModel != null)
			{
				foreach (KeyValuePair<string, List<PPStoryModel>> storyModel4 in HimariStoryModel.EventStoryModel.StoryModels)
				{
					foreach (PPStoryModel item4 in storyModel4.Value)
					{
						if (item4.GetStoryId(triggerTimesPlus: false) == dialogueId)
						{
							return item4;
						}
					}
				}
			}
			return null;
		}

		public void UpdateCurrentTriggerStoryModel(PPStoryModel storyModel)
		{
			CurrentTriggerStoryModel = storyModel;
		}

		public List<string> GetWorkStateEventIds(PPWorkState workState)
		{
			return WorkStateMapEventModel.GetEventIds(workState);
		}

		public string GetUnderwearWangDesc(string itemId)
		{
			if (!m_UnderwearWangDescs.TryGetValue(itemId, out var value))
			{
				return null;
			}
			return value;
		}

		public bool IsHintReplacedByItemId(string itemId)
		{
			if (!string.IsNullOrEmpty(itemId) && m_HintReplacedItemIds != null)
			{
				return m_HintReplacedItemIds.Contains(itemId);
			}
			return false;
		}

		public string GetHintStoryIdByItemId(string itemId)
		{
			return GetHintStoryId(GetActorIdByItemId(itemId));
		}

		public string GetActorIdByItemId(string itemId)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				return "";
			}
			string text = itemId.ToLowerInvariant();
			if (text.Contains("iori"))
			{
				return "IoriSato";
			}
			if (text.Contains("rin"))
			{
				return "RinNakano";
			}
			if (text.Contains("hima"))
			{
				return "HimariKimura";
			}
			return "";
		}

		public string GetHintStoryId(string actorId)
		{
			if (string.IsNullOrEmpty(actorId))
			{
				return null;
			}
			if (!m_HintSettingsByActorId.TryGetValue(actorId, out var value))
			{
				return null;
			}
			int currentHintIndex = GetCurrentHintIndex(value);
			if (currentHintIndex >= value.Count)
			{
				return null;
			}
			return value[currentHintIndex].StoryId;
		}

		public bool IsHintCompleted(PPHintSetting hint)
		{
			List<string> list = hint.ConditionIds.Where((string id) => id != "OR" && id != "NOR").ToList();
			if (list.Count == 0)
			{
				return false;
			}
			if (hint.ConditionIds.Contains("NOR"))
			{
				return !list.Any(HasCompletedConditionId);
			}
			if (hint.ConditionIds.Contains("OR"))
			{
				return list.Any(HasCompletedConditionId);
			}
			return list.All(HasCompletedConditionId);
		}

		private int GetCurrentHintIndex(List<PPHintSetting> hints)
		{
			for (int i = 0; i < hints.Count; i++)
			{
				if (!IsHintCompleted(hints[i]))
				{
					return i;
				}
			}
			return hints.Count;
		}

		public void RevealHintByItemId(string itemId)
		{
			string actorIdByItemId = GetActorIdByItemId(itemId);
			if (!string.IsNullOrEmpty(actorIdByItemId) && m_HintSettingsByActorId.TryGetValue(actorIdByItemId, out var value) && value.Count != 0)
			{
				int num = Mathf.Min(GetCurrentHintIndex(value) + 1, value.Count);
				RevealedHintCounts.TryGetValue(actorIdByItemId, out var value2);
				if (num > value2)
				{
					RevealedHintCounts[actorIdByItemId] = num;
				}
			}
		}

		public List<string> GetRevealedHintActorIds()
		{
			List<string> list = new List<string>();
			foreach (string item in m_HintActorOrder)
			{
				if (RevealedHintCounts.TryGetValue(item, out var value) && value > 0)
				{
					list.Add(item);
				}
			}
			return list;
		}

		public List<PPHintSetting> GetRevealedHints(string actorId)
		{
			List<PPHintSetting> list = new List<PPHintSetting>();
			if (string.IsNullOrEmpty(actorId))
			{
				return list;
			}
			if (!m_HintSettingsByActorId.TryGetValue(actorId, out var value))
			{
				return list;
			}
			if (!RevealedHintCounts.TryGetValue(actorId, out var value2))
			{
				return list;
			}
			int num = Mathf.Min(value2, value.Count);
			for (int i = 0; i < num; i++)
			{
				list.Add(value[i]);
			}
			return list;
		}
	}
}
