using System;
using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPTasksModel
	{
		private readonly Dictionary<string, PPTaskModel> _allTasks;

		private readonly Dictionary<string, string> _captionToId;

		private readonly List<PPTaskModel> _storyTasks;

		private readonly List<PPTaskModel> _dailyTasks;

		public static PPTasksModel Create(PPTaskSettingsMeta meta)
		{
			return new PPTasksModel(meta);
		}

		private PPTasksModel(PPTaskSettingsMeta meta)
		{
			_allTasks = new Dictionary<string, PPTaskModel>();
			_captionToId = new Dictionary<string, string>();
			_storyTasks = new List<PPTaskModel>();
			_dailyTasks = new List<PPTaskModel>();
			foreach (PPTaskMeta task in meta.Tasks)
			{
				PPTaskModel pPTaskModel = PPTaskModel.Create(task);
				_allTasks.Add(pPTaskModel.ID, pPTaskModel);
				if (!string.IsNullOrEmpty(pPTaskModel.KeyCaption) && !_captionToId.ContainsKey(pPTaskModel.KeyCaption))
				{
					_captionToId.Add(pPTaskModel.KeyCaption, pPTaskModel.ID);
				}
				if (pPTaskModel.IsStoryTask)
				{
					_storyTasks.Add(pPTaskModel);
				}
				else
				{
					_dailyTasks.Add(pPTaskModel);
				}
			}
		}

		public PPTaskModel GetTaskById(string taskId)
		{
			_allTasks.TryGetValue(taskId, out var value);
			return value;
		}

		public string GetTaskIdByCaption(string captionKey)
		{
			if (_captionToId.TryGetValue(captionKey, out var value))
			{
				return value;
			}
			return null;
		}

		public static bool IsLegacyTaskIdKey(string savedKey)
		{
			if (!string.IsNullOrEmpty(savedKey))
			{
				return savedKey.All(char.IsDigit);
			}
			return false;
		}

		public bool TryResolveSavedTaskKey(string savedKey, out string taskId)
		{
			taskId = null;
			if (string.IsNullOrEmpty(savedKey))
			{
				return false;
			}
			if (IsLegacyTaskIdKey(savedKey))
			{
				if (!_allTasks.ContainsKey(savedKey))
				{
					return false;
				}
				taskId = savedKey;
				return true;
			}
			taskId = GetTaskIdByCaption(savedKey);
			return taskId != null;
		}

		public string GetSaveKeyById(string taskId)
		{
			PPTaskModel taskById = GetTaskById(taskId);
			if (taskById == null || string.IsNullOrEmpty(taskById.KeyCaption))
			{
				return taskId;
			}
			return taskById.KeyCaption;
		}

		public List<PPTaskModel> GetStoryTasks()
		{
			return _storyTasks;
		}

		public List<PPTaskModel> GetDailyTasks()
		{
			return _dailyTasks;
		}

		public List<string> GetRandomIncorrectAnswers(PPTaskModel task, int count)
		{
			return (from x in (from t in task.IsStoryTask ? _storyTasks : _dailyTasks
					where t.ID != task.ID
					select t.AnswerKey).Distinct()
				orderby Guid.NewGuid()
				select x).Take(count).ToList();
		}
	}
}
