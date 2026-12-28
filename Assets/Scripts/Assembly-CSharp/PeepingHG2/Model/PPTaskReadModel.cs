using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPTaskReadModel
	{
		public HashSet<string> ReadTaskIds { get; private set; }

		public static PPTaskReadModel Create()
		{
			return new PPTaskReadModel();
		}

		private PPTaskReadModel()
		{
			ReadTaskIds = new HashSet<string>();
		}

		public void Reload(HashSet<string> readIds)
		{
			ReadTaskIds = readIds ?? new HashSet<string>();
		}

		public void AddRead(string taskId)
		{
			if (!string.IsNullOrEmpty(taskId))
			{
				ReadTaskIds.Add(taskId);
			}
		}

		public bool IsRead(string taskId)
		{
			if (!string.IsNullOrEmpty(taskId))
			{
				return ReadTaskIds.Contains(taskId);
			}
			return false;
		}
	}
}
