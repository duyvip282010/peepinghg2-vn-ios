using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPTaskCompleteModel
	{
		public HashSet<string> CompletedTaskIds { get; private set; }

		public static PPTaskCompleteModel Create()
		{
			return new PPTaskCompleteModel();
		}

		private PPTaskCompleteModel()
		{
			CompletedTaskIds = new HashSet<string>();
		}

		public void Reload(HashSet<string> completedIds)
		{
			CompletedTaskIds = completedIds ?? new HashSet<string>();
		}

		public void AddCompleted(string taskId)
		{
			if (!string.IsNullOrEmpty(taskId))
			{
				CompletedTaskIds.Add(taskId);
			}
		}

		public bool IsCompleted(string taskId)
		{
			if (!string.IsNullOrEmpty(taskId))
			{
				return CompletedTaskIds.Contains(taskId);
			}
			return false;
		}
	}
}
