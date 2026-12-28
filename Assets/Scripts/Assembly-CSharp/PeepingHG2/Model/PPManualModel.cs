using System;
using System.Collections.Generic;
using PeepingHG2.Event;

namespace PeepingHG2.Model
{
	public class PPManualModel
	{
		public HashSet<string> UnlockedIds { get; private set; }

		public HashSet<string> ReadIds { get; private set; }

		public event PPDataEvent<string> OnEntryUnlocked;

		public event PPDataEvent<string> OnEntryRead;

		public static PPManualModel Create()
		{
			return new PPManualModel();
		}

		private PPManualModel()
		{
			UnlockedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			ReadIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}

		public bool Unlock(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return false;
			}
			if (!UnlockedIds.Contains(id))
			{
				UnlockedIds.Add(id);
				OnEntryUnlocked?.Invoke(id);
				return true;
			}
			return false;
		}

		public bool MarkRead(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return false;
			}
			if (!ReadIds.Contains(id))
			{
				ReadIds.Add(id);
				OnEntryRead?.Invoke(id);
				return true;
			}
			return false;
		}

		public bool IsRead(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				return ReadIds.Contains(id);
			}
			return false;
		}

		public void Reload(List<string> unlockedIds, List<string> readIds)
		{
			UnlockedIds.Clear();
			if (unlockedIds != null)
			{
				foreach (string unlockedId in unlockedIds)
				{
					UnlockedIds.Add(unlockedId);
				}
			}
			ReadIds.Clear();
			if (readIds == null)
			{
				return;
			}
			foreach (string readId in readIds)
			{
				ReadIds.Add(readId);
			}
		}
	}
}
