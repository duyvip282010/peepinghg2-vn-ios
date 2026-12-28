using System.Collections.Generic;

namespace PeepingHG2.Model
{
	public class PPStoryHypotheticalSlot
	{
		public PPWeekday Weekday;

		public PPTimeOfDay TimeOfDay;

		public Dictionary<string, PPCharacterSlotPlacement> Placements = new Dictionary<string, PPCharacterSlotPlacement>();

		public bool TryGetPlacement(string actorId, out PPCharacterSlotPlacement placement)
		{
			return Placements.TryGetValue(actorId, out placement);
		}
	}
}
