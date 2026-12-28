using System;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public class TimePhaseLightSettings
	{
		public PPTimeOfDay TimeOfDay;

		public Color LightColor = Color.white;

		[Range(0.5f, 2f)]
		public float LightIntensity = 1f;
	}
}
