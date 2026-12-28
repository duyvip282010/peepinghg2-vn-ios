using System;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavedMagneticData
	{
		public string Id;

		public int WeekDay;

		public int TimeOfDay;

		public float PositionX;

		public float PositionY;

		public float PositionZ;

		public bool IsOutOfTimeslot;

		public bool HasTriggeredDialogue;

		public bool HasHomePosition;

		public float HomeX;

		public float HomeY;
	}
}
