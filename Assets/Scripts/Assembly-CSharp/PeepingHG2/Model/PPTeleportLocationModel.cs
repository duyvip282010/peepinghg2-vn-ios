using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPTeleportLocationModel
	{
		public PPLocationType ToLocationType { get; private set; }

		public Vector3 ToPosition { get; private set; }

		public static PPTeleportLocationModel Create(PPLocationType toLocationType, Vector3 toPosition)
		{
			return new PPTeleportLocationModel(toLocationType, toPosition);
		}

		public static PPTeleportLocationModel Create(PPLocationType toLocationType, Transform toTransform)
		{
			return new PPTeleportLocationModel(toLocationType, toTransform.localPosition);
		}

		public PPTeleportLocationModel(PPLocationType toLocationType, Vector3 toPosition)
		{
			ToLocationType = toLocationType;
			ToPosition = toPosition;
		}
	}
}
