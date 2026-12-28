using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPTaskManager : PPMangerBase
	{
		public const int MAX_DAILY_TASKS = 5;

		private List<PPTaskModel> _currentDailyTasks = new List<PPTaskModel>();

		private readonly HashSet<PPTaskModel> _priorityDailyTasks = new HashSet<PPTaskModel>();

		private List<PPTaskModel> _availableStoryTasks = new List<PPTaskModel>();

		private readonly List<string> _unresolvedCompletedKeys = new List<string>();

		private readonly List<string> _unresolvedReadKeys = new List<string>();

		public PPTasksModel TasksModel { get; private set; }

		public PPTaskCompleteModel TaskCompleteModel { get; private set; }

		public PPTaskReadModel TaskReadModel { get; private set; }

		public bool HasActiveAvailableStoryTasks => _availableStoryTasks.Count > 0;

		public bool HasUnreadTasks { get; private set; }

		public event Action OnTasksUpdated;

		public event Action OnUnreadStatusChanged;

		public static PPTaskManager Create(PPTaskSettingsMeta taskSettings)
		{
			return new PPTaskManager(taskSettings);
		}

		private PPTaskManager(PPTaskSettingsMeta taskSettings)
		{
			TasksModel = PPTasksModel.Create(taskSettings);
			TaskCompleteModel = PPTaskCompleteModel.Create();
			TaskReadModel = PPTaskReadModel.Create();
			m_StoryManager.OnStoryEventChanged += CheckForNewStoryTasks;
			m_GameTimeManager.OnWeekdayChanged += RefreshDailyTasks;
			m_KeywordManager.OnKeywordUpdated += CheckForNewStoryTasks;
			m_StoryManager.OnConditionIdChanged += CheckForNewStoryTasks;
			m_GameManager.OnBagItemListUpdated += CheckForNewStoryTasks;
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			_currentDailyTasks.Clear();
			_priorityDailyTasks.Clear();
			_unresolvedCompletedKeys.Clear();
			_unresolvedReadKeys.Clear();
			if (data != null)
			{
				TaskCompleteModel.Reload(ResolveSavedTaskKeys(data.CompletedTaskIds, _unresolvedCompletedKeys, "CompletedTaskIds"));
				TaskReadModel.Reload(ResolveSavedTaskKeys(data.ReadTaskIds, _unresolvedReadKeys, "ReadTaskIds"));
				List<string> unresolvedKeys = new List<string>();
				foreach (string item in ResolveSavedTaskKeys(data.CurrentDailyTaskIds, unresolvedKeys, "CurrentDailyTaskIds"))
				{
					PPTaskModel taskById = TasksModel.GetTaskById(item);
					if (taskById != null)
					{
						_currentDailyTasks.Add(taskById);
					}
				}
				List<string> unresolvedKeys2 = new List<string>();
				foreach (string id in ResolveSavedTaskKeys(data.PriorityDailyTaskIds, unresolvedKeys2, "PriorityDailyTaskIds"))
				{
					PPTaskModel pPTaskModel = _currentDailyTasks.FirstOrDefault((PPTaskModel t) => t.ID == id);
					if (pPTaskModel != null)
					{
						_priorityDailyTasks.Add(pPTaskModel);
					}
				}
			}
			else
			{
				PushNewDailyTask();
			}
			CheckForNewStoryTasks();
			RefreshUnreadStatus();
			base.Reload(data, finish);
		}

		private HashSet<string> ResolveSavedTaskKeys(List<string> savedKeys, List<string> unresolvedKeys, string fieldName)
		{
			HashSet<string> hashSet = new HashSet<string>();
			if (savedKeys == null)
			{
				return hashSet;
			}
			int num = 0;
			foreach (string savedKey in savedKeys)
			{
				if (TasksModel.TryResolveSavedTaskKey(savedKey, out var taskId))
				{
					hashSet.Add(taskId);
					if (PPTasksModel.IsLegacyTaskIdKey(savedKey))
					{
						num++;
					}
				}
				else if (!string.IsNullOrEmpty(savedKey) && !unresolvedKeys.Contains(savedKey))
				{
					unresolvedKeys.Add(savedKey);
				}
			}
			_ = 0;
			if (unresolvedKeys.Count > 0)
			{
				PPLog.Warning(string.Format("[PPTaskManager] {0} 有 {1} 筆在目前任務表找不到：{2}", fieldName, unresolvedKeys.Count, string.Join(", ", unresolvedKeys)));
			}
			return hashSet;
		}

		public List<string> GetCompletedTaskKeysForSave()
		{
			return ToSaveKeys(TaskCompleteModel.CompletedTaskIds, _unresolvedCompletedKeys);
		}

		public List<string> GetReadTaskKeysForSave()
		{
			return ToSaveKeys(TaskReadModel.ReadTaskIds, _unresolvedReadKeys);
		}

		public List<string> GetCurrentDailyTaskKeysForSave()
		{
			return _currentDailyTasks.Select((PPTaskModel t) => TasksModel.GetSaveKeyById(t.ID)).ToList();
		}

		public List<string> GetPriorityDailyTaskKeysForSave()
		{
			return (from t in _currentDailyTasks.Where(_priorityDailyTasks.Contains)
				select TasksModel.GetSaveKeyById(t.ID)).ToList();
		}

		private List<string> ToSaveKeys(IEnumerable<string> taskIds, IEnumerable<string> unresolvedKeys)
		{
			return taskIds.Select(TasksModel.GetSaveKeyById).Concat(unresolvedKeys).Distinct()
				.ToList();
		}

		public List<PPTaskModel> GetActiveStoryTasks()
		{
			return _availableStoryTasks.OrderBy(IsTaskCompleted).ThenBy(GetSortOrder).ThenBy((PPTaskModel task) => task.ID)
				.ToList();
		}

		public List<PPTaskModel> GetActiveDailyTasks()
		{
			return _currentDailyTasks.OrderBy(GetSortOrder).ThenBy((PPTaskModel task) => task.ID).ToList();
		}

		private static int GetSortOrder(PPTaskModel task)
		{
			if (!int.TryParse(task.ID, out var result))
			{
				return int.MaxValue;
			}
			return result;
		}

		public bool IsTaskCompleted(PPTaskModel task)
		{
			if (task != null && task.IsStoryTask)
			{
				return TaskCompleteModel.IsCompleted(task.ID);
			}
			return false;
		}

		public bool IsTaskCompleted(string taskKey)
		{
			if (TasksModel.TryResolveSavedTaskKey(taskKey, out var taskId))
			{
				return TaskCompleteModel.IsCompleted(taskId);
			}
			return false;
		}

		public bool IsTaskRead(string taskId)
		{
			return TaskReadModel.IsRead(taskId);
		}

		public void MarkTaskAsRead(string taskId)
		{
			if (!string.IsNullOrEmpty(taskId) && !TaskReadModel.IsRead(taskId))
			{
				TaskReadModel.AddRead(taskId);
				OnTasksUpdated?.Invoke();
				RefreshUnreadStatus();
			}
		}

		public bool CheckUnreadStatus()
		{
			return _availableStoryTasks.Any((PPTaskModel t) => !TaskReadModel.IsRead(t.ID) && !IsTaskCompleted(t));
		}

		private void RefreshUnreadStatus()
		{
			bool flag = CheckUnreadStatus();
			if (flag != HasUnreadTasks)
			{
				HasUnreadTasks = flag;
				OnUnreadStatusChanged?.Invoke();
			}
		}

		public int GetCompletedStoryTaskPerformance()
		{
			return (from task in TasksModel.GetStoryTasks()
				where TaskCompleteModel.IsCompleted(task.ID) && m_StoryManager.AreAllConditionsMet(task.NeedConditionIDs)
				select task).Sum((PPTaskModel task) => task.PerformanceAmount);
		}

		public bool IsActionTaskProgressCompleted(PPTaskModel task)
		{
			if (task == null || task.ActionType != PPTaskAction.ActionInstruction)
			{
				return false;
			}
			string key = task.TaskAnswer.TableEntryReference.Key;
			return m_StoryManager.HasCompletedConditionId(key);
		}

		public void RefreshDailyTasks()
		{
			if (PushNewDailyTask())
			{
				OnTasksUpdated?.Invoke();
			}
		}

		private bool PushNewDailyTask()
		{
			PPTaskModel evicting = ((_currentDailyTasks.Count >= 5) ? _currentDailyTasks[0] : null);
			HashSet<string> heldIds = new HashSet<string>(from task in _currentDailyTasks
				where task != evicting
				select task.ID);
			List<PPTaskModel> list = (from task in TasksModel.GetDailyTasks()
				where !heldIds.Contains(task.ID) && IsTaskUnlocked(task)
				where !task.IsOneTime || !TaskCompleteModel.IsCompleted(task.ID)
				select task).ToList();
			bool flag = Enumerable.Count(_priorityDailyTasks, (PPTaskModel task) => task != evicting) < GetPriorityDailyTaskSlotCount();
			PPTaskModel pPTaskModel = null;
			if (flag)
			{
				pPTaskModel = PickRandom(list.Where((PPTaskModel task) => !TaskCompleteModel.IsCompleted(task.ID)));
			}
			if (pPTaskModel == null)
			{
				pPTaskModel = PickRandom(list);
			}
			if (pPTaskModel == null)
			{
				return false;
			}
			if (evicting != null)
			{
				_currentDailyTasks.RemoveAt(0);
				_priorityDailyTasks.Remove(evicting);
			}
			_currentDailyTasks.Add(pPTaskModel);
			if (flag)
			{
				_priorityDailyTasks.Add(pPTaskModel);
			}
			return true;
		}

		private static PPTaskModel PickRandom(IEnumerable<PPTaskModel> candidates)
		{
			return candidates.OrderBy((PPTaskModel x) => Guid.NewGuid()).FirstOrDefault();
		}

		private static int GetPriorityDailyTaskSlotCount()
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			if (pPGameDesignConfig == null)
			{
				return 0;
			}
			return Math.Max(0, Math.Min(pPGameDesignConfig.PriorityDailyTaskSlotCount, 5));
		}

		public void CheckForNewStoryTasks()
		{
			List<PPTaskModel> storyTasks = TasksModel.GetStoryTasks();
			_availableStoryTasks.RemoveAll((PPTaskModel pPTaskModel) => !TaskCompleteModel.IsCompleted(pPTaskModel.ID) && !IsTaskUnlocked(pPTaskModel));
			foreach (PPTaskModel task in storyTasks)
			{
				if ((TaskCompleteModel.IsCompleted(task.ID) || IsTaskUnlocked(task)) && !_availableStoryTasks.Any((PPTaskModel t) => t.ID == task.ID))
				{
					_availableStoryTasks.Add(task);
				}
			}
			OnTasksUpdated?.Invoke();
			RefreshUnreadStatus();
		}

		public bool SubmitTaskAnswer(PPTaskModel task, string playerAnswerKey)
		{
			if (task == null || string.IsNullOrEmpty(playerAnswerKey))
			{
				return false;
			}
			if (task.TaskAnswer.TableEntryReference.Key.Equals(playerAnswerKey, StringComparison.OrdinalIgnoreCase))
			{
				CompleteTask(task);
				return true;
			}
			return false;
		}

		public void RedeemActionTaskReward(PPTaskModel task)
		{
			if (task != null && task.ActionType == PPTaskAction.ActionInstruction && IsActionTaskProgressCompleted(task))
			{
				CompleteTask(task);
			}
		}

		private void CompleteTask(PPTaskModel task)
		{
			if (task.IsStoryTask ? (!TaskCompleteModel.IsCompleted(task.ID)) : _currentDailyTasks.Contains(task))
			{
				TaskCompleteModel.AddCompleted(task.ID);
				if (task.PerformanceAmount > 0)
				{
					m_GameManager.AddWorkPerformance(task.PerformanceAmount);
				}
				if (task.GoldAmount > 0)
				{
					m_GameManager.UpdateGold(task.GoldAmount);
				}
				if (!task.IsStoryTask)
				{
					_currentDailyTasks.Remove(task);
					_priorityDailyTasks.Remove(task);
				}
				CheckForNewStoryTasks();
			}
			OnTasksUpdated?.Invoke();
		}

		private bool IsTaskUnlocked(PPTaskModel task)
		{
			if (!m_StoryManager.AreAllConditionsMet(task.NeedConditionIDs))
			{
				return false;
			}
			foreach (string needTaskID in task.NeedTaskIDs)
			{
				string taskIdByCaption = TasksModel.GetTaskIdByCaption(needTaskID);
				if (string.IsNullOrEmpty(taskIdByCaption) || !TaskCompleteModel.IsCompleted(taskIdByCaption))
				{
					return false;
				}
			}
			return true;
		}
	}
}
