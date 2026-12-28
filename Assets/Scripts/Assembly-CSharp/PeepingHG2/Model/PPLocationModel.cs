using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPLocationModel
	{
		public PPLocationType LocationType;

		public string LocationName;

		public Vector2 Position;

		public PPInteractableLocation Location;

		public Transform EntranceTransform => Location.EntranceTransform;

		public PPLocationModel(PPLocationType locationType, string locationName, PPInteractableLocation location)
		{
			LocationType = locationType;
			LocationName = locationName;
			if (location != null)
			{
				Position = location.transform.position;
			}
			Location = location;
		}

		public Vector3 GetEntrancePosition(string entranceName)
		{
			if (Location == null)
			{
				return Vector3.zero;
			}
			if (!string.IsNullOrEmpty(entranceName))
			{
				PPEntrance pPEntrance = Location.Entrances.Find((PPEntrance e) => e.EntranceName == entranceName);
				if (pPEntrance.EntranceTransform != null)
				{
					return pPEntrance.EntranceTransform.localPosition;
				}
			}
			if (!(EntranceTransform != null))
			{
				return Vector3.zero;
			}
			return EntranceTransform.localPosition;
		}
	}
}
