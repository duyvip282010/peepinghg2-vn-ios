using System;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public class PPCharacterCheckNeedShowData
	{
		public int Index;

		public Transform Transform;

		public Vector3 Position => Transform.position;
	}
}
