using System;
using UnityEngine;

namespace LuXuan.Teleport
{
	[Serializable]
	public readonly struct TeleportDetails
	{
		public readonly Vector3 Destination;

		public readonly Vector3 FacingDirection;

		public TeleportDetails(Vector3 destination, Vector3 facingDirection)
		{
			Destination = destination;
			FacingDirection = facingDirection;
		}
	}
}
