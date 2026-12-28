using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "gallery_stories_meta", menuName = "PeepingHG2/畫廊設定")]
	public class PPGalleryStoriesMeta : ScriptableObject
	{
		public LocalizedString DefaultUnlockHint;

		public PPBgmSettingsMeta BgmSettings;

		public PPAmbienceSettingsMeta AmbienceSettings;

		public PPPartySettingsMeta PartySettings;

		public List<PPGalleryEntry> Entries = new List<PPGalleryEntry>();

		public List<PPGalleryActorGroup> ActorGroups = new List<PPGalleryActorGroup>();

		private Dictionary<string, PPGalleryEntry> m_EntryLookup;

		public void InvalidateLookup()
		{
			m_EntryLookup = null;
		}

		public PPGalleryEntry GetEntry(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			if (m_EntryLookup == null)
			{
				m_EntryLookup = new Dictionary<string, PPGalleryEntry>();
				if (Entries != null)
				{
					foreach (PPGalleryEntry entry in Entries)
					{
						if (entry != null && !string.IsNullOrEmpty(entry.Id) && !m_EntryLookup.ContainsKey(entry.Id))
						{
							m_EntryLookup.Add(entry.Id, entry);
						}
					}
				}
			}
			m_EntryLookup.TryGetValue(id, out var value);
			return value;
		}

		public List<PPGalleryEntry> GetEntries(PPGalleryActorGroup actorGroup, PPGalleryEntryType type)
		{
			List<PPGalleryEntry> list = new List<PPGalleryEntry>();
			if (actorGroup == null || actorGroup.EntryIds == null)
			{
				return list;
			}
			foreach (string entryId in actorGroup.EntryIds)
			{
				PPGalleryEntry entry = GetEntry(entryId);
				if (entry != null && entry.Type == type)
				{
					list.Add(entry);
				}
			}
			return list;
		}

		public IEnumerable<string> EnumerateEntryIds(PPGalleryActorGroup actorGroup, PPGalleryEntryType type)
		{
			if (actorGroup == null || actorGroup.EntryIds == null)
			{
				yield break;
			}
			foreach (string entryId in actorGroup.EntryIds)
			{
				PPGalleryEntry entry = GetEntry(entryId);
				if (entry != null && entry.Type == type)
				{
					yield return entry.Id;
				}
			}
		}

		public LocalizedString GetUnlockHint(PPGalleryEntry entry)
		{
			if (entry != null && entry.HasUnlockHint)
			{
				return entry.UnlockHint;
			}
			if (DefaultUnlockHint != null && !DefaultUnlockHint.IsEmpty)
			{
				return DefaultUnlockHint;
			}
			return null;
		}
	}
}
