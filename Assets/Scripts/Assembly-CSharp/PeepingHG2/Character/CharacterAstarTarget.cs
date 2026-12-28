using System;
using UnityEngine;

namespace PeepingHG2.Character
{
	[Serializable]
	public class CharacterAstarTarget
	{
		public Transform TargetTransform;

		public Vector3 TargetPosition;

		public Vector3 GetPosition()
		{
			if (TargetTransform != null)
			{
				return TargetTransform.position;
			}
			return TargetPosition;
		}
	}
}
