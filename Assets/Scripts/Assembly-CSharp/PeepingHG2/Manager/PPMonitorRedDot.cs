using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPMonitorRedDot
	{
		private readonly PPMonitorManager m_MonitorManager;

		private readonly HashSet<string> m_SeenStoryIds = new HashSet<string>();

		private readonly Dictionary<string, bool> m_HasNewByMonitor = new Dictionary<string, bool>();

		private bool m_HasAny;

		private bool m_IsReady;

		private bool m_IsDirty = true;

		private bool m_HasSubscribed;

		private bool m_HasLoggedError;

		private static readonly PPWeekday[] s_Weekdays = new PPWeekday[7]
		{
			PPWeekday.Monday,
			PPWeekday.Tuesday,
			PPWeekday.Wednesday,
			PPWeekday.Thursday,
			PPWeekday.Friday,
			PPWeekday.Saturday,
			PPWeekday.Sunday
		};

		private static readonly PPTimeOfDay[] s_TimeOfDays = new PPTimeOfDay[4]
		{
			PPTimeOfDay.Morning,
			PPTimeOfDay.Afternoon,
			PPTimeOfDay.Evening,
			PPTimeOfDay.Night
		};

		private bool m_IsNotifyPending;

		private List<PPCharacterSettingModel> m_CachedPlacementLayers;

		private HashSet<string> m_CachedPlacementActorIds;

		private PPMonitorContentIndex Index
		{
			get
			{
				if (!(Singleton<PPSceneFinder>.Instance != null))
				{
					return null;
				}
				return Singleton<PPSceneFinder>.Instance.MonitorContentIndex;
			}
		}

		public bool HasAny
		{
			get
			{
				EnsureEvaluated();
				return m_HasAny;
			}
		}

		public event PPSimpleEvent OnChanged;

		public PPMonitorRedDot(PPMonitorManager monitorManager)
		{
			m_MonitorManager = monitorManager;
		}

		public void Reload(SavedRecordData_Game data)
		{
			m_IsReady = false;
			m_SeenStoryIds.Clear();
			if (data?.SeenMonitorStoryIds != null)
			{
				foreach (string seenMonitorStoryId in data.SeenMonitorStoryIds)
				{
					if (!string.IsNullOrEmpty(seenMonitorStoryId))
					{
						m_SeenStoryIds.Add(seenMonitorStoryId);
					}
				}
			}
			m_IsDirty = true;
		}

		public void SetReady()
		{
			SubscribeSources();
			m_IsReady = true;
			MarkDirty();
		}

		public List<string> GetSaveData()
		{
			return m_SeenStoryIds.ToList();
		}

		private void SubscribeSources()
		{
			if (!m_HasSubscribed)
			{
				m_HasSubscribed = true;
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				instance.StoryManager.OnConditionIdChanged += MarkDirty;
				instance.StoryManager.OnStoryEventChanged += MarkDirty;
				instance.KeywordManager.OnKeywordUpdated += MarkDirty;
				instance.GameManager.OnBagItemListUpdated += MarkDirty;
				instance.GameManager.GameModel.OnWorkStateChanged += MarkDirty;
				m_MonitorManager.OnMonitorSetup += MarkDirty;
			}
		}

		private void MarkDirty()
		{
			m_IsDirty = true;
			if (m_IsReady && !m_IsNotifyPending)
			{
				m_IsNotifyPending = true;
				NotifyNextFrame().Forget();
			}
		}

		private async UniTaskVoid NotifyNextFrame()
		{
			await UniTask.Yield();
			m_IsNotifyPending = false;
			if (m_IsReady)
			{
				OnChanged?.Invoke();
			}
		}

		public bool IsStorySeen(string storyId)
		{
			if (!string.IsNullOrEmpty(storyId))
			{
				return m_SeenStoryIds.Contains(storyId);
			}
			return false;
		}

		public void MarkStorySeen(string storyId)
		{
			if (!string.IsNullOrEmpty(storyId) && m_SeenStoryIds.Add(storyId))
			{
				MarkDirty();
			}
		}

		public bool HasNew(string monitorId)
		{
			EnsureEvaluated();
			bool value = default;
			return (!string.IsNullOrEmpty(monitorId) && m_HasNewByMonitor.TryGetValue(monitorId, out value)) & value;
		}

		private void EnsureEvaluated()
		{
			if (!m_IsReady || !m_IsDirty)
			{
				return;
			}
			m_IsDirty = false;
			m_HasNewByMonitor.Clear();
			m_HasAny = false;
			try
			{
				foreach (PPMonitorRedDotReason item in Evaluate())
				{
					if (item.IsInstalled)
					{
						m_HasNewByMonitor[item.MonitorId] = true;
						m_HasAny = true;
					}
				}
			}
			catch (Exception arg)
			{
				if (!m_HasLoggedError)
				{
					m_HasLoggedError = true;
					PPLog.Error($"[MonitorRedDot] 判定失敗，紅點一律不亮：{arg}");
				}
				m_HasNewByMonitor.Clear();
				m_HasAny = false;
			}
		}

		public List<PPMonitorRedDotReason> Explain()
		{
			if (!m_IsReady)
			{
				return new List<PPMonitorRedDotReason>();
			}
			return Evaluate();
		}

		private List<PPMonitorRedDotReason> Evaluate()
		{
			List<PPMonitorRedDotReason> list = new List<PPMonitorRedDotReason>();
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPStoryManager storyManager = instance.StoryManager;
			PPKeywordManager keywordManager = instance.KeywordManager;
			PPMonitorContentIndex index = Index;
			HashSet<string> hashSet = new HashSet<string>(m_MonitorManager.GetRedDotMonitorIds());
			List<string> monitorTriggerIds = GetMonitorTriggerIds(storyManager);
			List<PPMonitorContentIndex.BubbleEntry> list2 = ((index != null) ? index.Bubbles.Where((PPMonitorContentIndex.BubbleEntry b) => b != null && b.MonitorIds != null && b.MonitorIds.Count > 0).ToList() : new List<PPMonitorContentIndex.BubbleEntry>());
			if (monitorTriggerIds.Count == 0 && list2.Count == 0)
			{
				return list;
			}
			List<PPCharacterSettingModel> characterSettingLayers = instance.GetCharacterSettingLayers();
			HashSet<string> hashSet2 = new HashSet<string>(GetPlacementActorIds(characterSettingLayers));
			HashSet<string> hashSet3 = new HashSet<string>(monitorTriggerIds);
			foreach (PPMonitorContentIndex.BubbleEntry item in list2)
			{
				hashSet3.Add(item.ActorId);
			}
			hashSet2.IntersectWith(hashSet3);
			PPWeekday[] array = s_Weekdays;
			foreach (PPWeekday weekday in array)
			{
				PPTimeOfDay[] array2 = s_TimeOfDays;
				foreach (PPTimeOfDay timeOfDay in array2)
				{
					PPStoryHypotheticalSlot pPStoryHypotheticalSlot = new PPStoryHypotheticalSlot
					{
						Weekday = weekday,
						TimeOfDay = timeOfDay,
						Placements = instance.SimulateCharacterPlacements(weekday, timeOfDay, characterSettingLayers, hashSet2)
					};
					foreach (string item2 in monitorTriggerIds)
					{
						PPStoryModel pPStoryModel = storyManager.TryGetStoryModelByTriggerId(item2, verbose: false, pPStoryHypotheticalSlot);
						if (pPStoryModel == null || !pPStoryModel.NeedModel.IsMonitor || pPStoryModel.MonitorIds.Count == 0)
						{
							continue;
						}
						string storyId = pPStoryModel.GetStoryId(triggerTimesPlus: false);
						bool flag = !IsStorySeen(storyId);
						List<string> missingKeywords = GetMissingKeywords(index?.GetStoryKeywordIds(storyId), keywordManager);
						if (!flag && missingKeywords.Count == 0)
						{
							continue;
						}
						foreach (string monitorId in pPStoryModel.MonitorIds)
						{
							if (m_MonitorManager.IsKnownMonitorId(monitorId))
							{
								list.Add(new PPMonitorRedDotReason
								{
									MonitorId = monitorId,
									IsInstalled = hashSet.Contains(monitorId),
									Weekday = weekday,
									TimeOfDay = timeOfDay,
									Source = $"劇情 {storyId}（event {pPStoryModel.EventId}／列 {pPStoryModel.Id}／trigger {item2}）",
									IsUnseen = flag,
									MissingKeywordIds = missingKeywords
								});
							}
						}
					}
					foreach (PPMonitorContentIndex.BubbleEntry item3 in list2)
					{
						if (!pPStoryHypotheticalSlot.TryGetPlacement(item3.ActorId, out var placement) || !placement.IsShow || placement.State != item3.State)
						{
							continue;
						}
						List<string> missingKeywords2 = GetMissingKeywords(item3.KeywordIds, keywordManager);
						if (missingKeywords2.Count == 0)
						{
							continue;
						}
						foreach (string monitorId2 in item3.MonitorIds)
						{
							if (m_MonitorManager.IsKnownMonitorId(monitorId2))
							{
								list.Add(new PPMonitorRedDotReason
								{
									MonitorId = monitorId2,
									IsInstalled = hashSet.Contains(monitorId2),
									Weekday = weekday,
									TimeOfDay = timeOfDay,
									Source = "泡泡 " + item3.ConfigName + "（" + item3.ActorId + "／狀態 " + item3.State + "）",
									IsUnseen = false,
									MissingKeywordIds = missingKeywords2
								});
							}
						}
					}
				}
			}
			return list;
		}

		private HashSet<string> GetPlacementActorIds(List<PPCharacterSettingModel> layers)
		{
			if (m_CachedPlacementActorIds == null || m_CachedPlacementLayers == null || !m_CachedPlacementLayers.SequenceEqual(layers))
			{
				m_CachedPlacementLayers = layers;
				m_CachedPlacementActorIds = PPMainApplication.CollectPlacementActorIds(layers);
			}
			return m_CachedPlacementActorIds;
		}

		private static List<string> GetMonitorTriggerIds(PPStoryManager storyManager)
		{
			List<string> list = new List<string>();
			PPCurrentStoryModel[] array = new PPCurrentStoryModel[4] { storyManager.MainStoryModel, storyManager.IoriStoryModel, storyManager.RinStoryModel, storyManager.HimariStoryModel };
			for (int i = 0; i < array.Length; i++)
			{
				PPEventStoryModel pPEventStoryModel = array[i]?.EventStoryModel;
				if (pPEventStoryModel == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, List<PPStoryModel>> storyModel in pPEventStoryModel.StoryModels)
				{
					if (!string.IsNullOrEmpty(storyModel.Key) && !list.Contains(storyModel.Key) && storyModel.Value.Any((PPStoryModel row) => row.NeedModel.IsMonitor && row.MonitorIds.Count > 0))
					{
						list.Add(storyModel.Key);
					}
				}
			}
			return list;
		}

		private static List<string> GetMissingKeywords(IReadOnlyList<string> keywordIds, PPKeywordManager keywordManager)
		{
			List<string> list = new List<string>();
			if (keywordIds == null)
			{
				return list;
			}
			foreach (string keywordId in keywordIds)
			{
				if (!keywordManager.HasCompletedKeyId(keywordId))
				{
					list.Add(keywordId);
				}
			}
			return list;
		}
	}
}
