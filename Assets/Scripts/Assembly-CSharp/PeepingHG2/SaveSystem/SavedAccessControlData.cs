using System;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedAccessControlData
	{
		public string ActorId;

		public int LocationType;

		public bool IsAccessible;
	}
}
