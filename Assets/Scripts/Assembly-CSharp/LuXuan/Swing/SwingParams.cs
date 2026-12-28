using System;
using UnityEngine;

namespace LuXuan.Swing
{
	[Serializable]
	public struct SwingParams
	{
		public float Amplitude;

		public float Frequency;

		[Range(0f, 1f)]
		public float Offset;

		public AnimationCurve Curve;

		public SwingParams(float amplitude, float frequency, float offset, AnimationCurve curve)
		{
			Amplitude = amplitude;
			Frequency = frequency;
			Offset = offset;
			Curve = curve;
		}
	}
}
