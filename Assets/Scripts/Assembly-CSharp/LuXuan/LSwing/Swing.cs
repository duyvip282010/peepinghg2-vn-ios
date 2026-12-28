using LuXuan.Swing;
using UnityEngine;

namespace LuXuan.LSwing
{
	public abstract class Swing : MonoBehaviour
	{
		[SerializeField]
		private float _globalAmplitude = 1f;

		[SerializeField]
		private float _globalFrequency = 1f;

		[Range(0f, 1f)]
		[SerializeField]
		private float _globalOffset;

		public float GlobalAmplitude
		{
			get
			{
				return _globalAmplitude;
			}
			set
			{
				_globalAmplitude = value;
			}
		}

		public float GlobalFrequency
		{
			get
			{
				return _globalFrequency;
			}
			set
			{
				_globalFrequency = value;
			}
		}

		public float GlobalOffset
		{
			get
			{
				return _globalOffset;
			}
			set
			{
				_globalOffset = value;
			}
		}

		protected virtual float SwingValue(SwingParams sParams)
		{
			float num = sParams.Amplitude * GlobalAmplitude;
			float num2 = sParams.Frequency * GlobalFrequency;
			if (num == 0f)
			{
				return 0f;
			}
			if (num2 == 0f)
			{
				return 0f;
			}
			float num3 = sParams.Offset + GlobalOffset;
			float num4 = 1f / num2;
			float num5 = sParams.Curve.Evaluate(Mathf.InverseLerp(0f, num4, (num3 + Time.time) % num4));
			return num * num5;
		}
	}
}
