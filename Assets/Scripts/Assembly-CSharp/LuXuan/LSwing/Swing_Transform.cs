using System;
using LuXuan.Swing;
using R3;
using R3.Triggers;
using UnityEngine;

namespace LuXuan.LSwing
{
	public class Swing_Transform : Swing
	{
		[Serializable]
		public struct Vector3SwingParams
		{
			public SwingParamsWithEnabled X;

			public SwingParamsWithEnabled Y;

			public SwingParamsWithEnabled Z;

			public Vector3SwingParams(SwingParamsWithEnabled x, SwingParamsWithEnabled y, SwingParamsWithEnabled z)
			{
				X = x;
				Y = y;
				Z = z;
			}
		}

		[SerializeField]
		private Transform _trans;

		[SerializeField]
		private Vector3SwingParams _swingPosition;

		[SerializeField]
		private Vector3SwingParams _swingEulerAngle;

		[SerializeField]
		private Vector3SwingParams _swingScale;

		public Vector3 CenterPos { get; set; } = Vector3.zero;

		public Vector3 CenterAngle { get; set; } = Vector3.zero;

		public Vector3 CenterSacle { get; set; } = Vector3.zero;

		public Vector3SwingParams SwingPosition
		{
			get
			{
				return _swingPosition;
			}
			set
			{
				_swingPosition = value;
			}
		}

		public Vector3SwingParams SwingEulerAngle
		{
			get
			{
				return _swingEulerAngle;
			}
			set
			{
				_swingEulerAngle = value;
			}
		}

		public Vector3SwingParams SwingScale
		{
			get
			{
				return _swingScale;
			}
			set
			{
				_swingScale = value;
			}
		}

		private void Awake()
		{
			CenterPos = _trans.localPosition;
			CenterAngle = _trans.localEulerAngles;
			CenterSacle = _trans.localScale;
		}

		private void Start()
		{
			this.UpdateAsObservable().Subscribe((Unit _) =>
			{
				UpdateTransform();
			});
		}

		public void UpdateTransform()
		{
			_trans.localPosition = UpdateVector3(_trans.localPosition, CenterPos, _swingPosition);
			_trans.localEulerAngles = UpdateVector3(_trans.localEulerAngles, CenterAngle, _swingEulerAngle);
			_trans.localScale = UpdateVector3(_trans.localScale, CenterSacle, _swingScale);
		}

		private Vector3 UpdateVector3(Vector3 current, Vector3 center, Vector3SwingParams swingParams)
		{
			if (swingParams.X.Enabled)
			{
				current.x = center.x + SwingValue(swingParams.X.Params);
			}
			if (swingParams.Y.Enabled)
			{
				current.y = center.y + SwingValue(swingParams.Y.Params);
			}
			if (swingParams.Z.Enabled)
			{
				current.z = center.z + SwingValue(swingParams.Z.Params);
			}
			return current;
		}
	}
}
