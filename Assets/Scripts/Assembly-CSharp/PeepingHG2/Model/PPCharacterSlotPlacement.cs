namespace PeepingHG2.Model
{
	public struct PPCharacterSlotPlacement
	{
		public PPLocationType LocationType;

		public string State;

		public bool IsShow => LocationType.IsShow();
	}
}
