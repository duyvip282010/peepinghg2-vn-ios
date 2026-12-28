using System;
using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPManualManager : PPMangerBase
	{
		private PPManualSettingsMeta _settings;

		private Dictionary<string, PPManualEntryMeta> _entryMap;

		public PPManualModel ManualModel { get; private set; }

		public event PPSimpleEvent OnManualUnlockUpdated;

		public event PPSimpleEvent OnManualReadUpdated;

		public static PPManualManager Create(PPManualSettingsMeta settings)
		{
			return new PPManualManager(settings);
		}

		private PPManualManager(PPManualSettingsMeta settings)
		{
			_settings = settings;
			_entryMap = new Dictionary<string, PPManualEntryMeta>(StringComparer.OrdinalIgnoreCase);
			ManualModel = PPManualModel.Create();
			if (_settings != null && _settings.ManualEntries != null)
			{
				foreach (PPManualEntryMeta manualEntry in _settings.ManualEntries)
				{
					if (!_entryMap.ContainsKey(manualEntry.Id))
					{
						_entryMap.Add(manualEntry.Id, manualEntry);
					}
				}
			}
			ManualModel.OnEntryUnlocked += HandleOnEntryUnlocked;
			ManualModel.OnEntryRead += HandleOnEntryRead;
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (data != null)
			{
				if (data.UnlockedManualIds != null)
				{
					list.AddRange(data.UnlockedManualIds);
				}
				if (data.ReadManualIds != null)
				{
					list2.AddRange(data.ReadManualIds);
				}
			}
			if (_settings != null && _settings.ManualEntries != null)
			{
				foreach (PPManualEntryMeta manualEntry in _settings.ManualEntries)
				{
					if (manualEntry.IsUnlockedByDefault)
					{
						list.Add(manualEntry.Id);
					}
				}
			}
			ManualModel.Reload(list.Distinct().ToList(), list2.Distinct().ToList());
			base.Reload(data, finish);
		}

		public bool HasEntry(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				return _entryMap.ContainsKey(id);
			}
			return false;
		}

		public PPManualEntryMeta GetEntry(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			_entryMap.TryGetValue(id, out var value);
			return value;
		}

		public void Unlock(string id)
		{
			ManualModel.Unlock(id);
		}

		public bool HasCheckedTutorial(string id)
		{
			if (ManualModel.UnlockedIds.Contains(id))
			{
				return true;
			}
			Unlock(id);
			return false;
		}

		public bool IsUnlocked(string id)
		{
			return ManualModel.UnlockedIds.Contains(id);
		}

		public void MarkRead(string id)
		{
			if (IsUnlocked(id))
			{
				ManualModel.MarkRead(id);
			}
		}

		public bool IsRead(string id)
		{
			return ManualModel.IsRead(id);
		}

		public bool HasUnread(string id)
		{
			if (IsUnlocked(id))
			{
				return !IsRead(id);
			}
			return false;
		}

		public bool HasAnyUnread()
		{
			foreach (string unlockedId in ManualModel.UnlockedIds)
			{
				if (!ManualModel.IsRead(unlockedId))
				{
					return true;
				}
			}
			return false;
		}

		public List<string> GetUnlockedIds()
		{
			return ManualModel.UnlockedIds.ToList();
		}

		public List<string> GetReadIds()
		{
			return ManualModel.ReadIds.ToList();
		}

		public List<PPManualEntryMeta> GetAllUnlockedEntries()
		{
			List<PPManualEntryMeta> list = new List<PPManualEntryMeta>();
			if (_settings != null && _settings.ManualEntries != null)
			{
				foreach (PPManualEntryMeta manualEntry in _settings.ManualEntries)
				{
					if (ManualModel.UnlockedIds.Contains(manualEntry.Id))
					{
						list.Add(manualEntry);
					}
				}
			}
			return list;
		}

		private void HandleOnEntryUnlocked(string id)
		{
			OnManualUnlockUpdated?.Invoke();
		}

		private void HandleOnEntryRead(string id)
		{
			OnManualReadUpdated?.Invoke();
		}
	}
}
