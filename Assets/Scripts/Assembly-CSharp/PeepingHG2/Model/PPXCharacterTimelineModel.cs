using System.Collections.Generic;
using System.Linq;
using PeepingHG2.Event;

namespace PeepingHG2.Model
{
	public class PPXCharacterTimelineModel
	{
		public PPSimpleEvent OnUnlockStateChanged;

		public string CharacterId { get; private set; }

		public PPXCharacterProfileModel Profile { get; set; }

		public List<PPXPostThreadModel> Threads { get; private set; }

		public List<PPXPostThreadModel> UnlockedThreads { get; private set; } = new List<PPXPostThreadModel>();

		public PPXCharacterTimelineModel(string characterId)
		{
			CharacterId = characterId;
			Threads = new List<PPXPostThreadModel>();
		}

		public void SetUnlockedThreads(List<PPXPostThreadModel> newUnlockedThreads)
		{
			if (newUnlockedThreads.Count != UnlockedThreads.Count || !newUnlockedThreads.SequenceEqual(UnlockedThreads))
			{
				UnlockedThreads = newUnlockedThreads;
				OnUnlockStateChanged?.Invoke();
			}
		}
	}
}
