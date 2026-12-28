using System;
using LuXuan.Unity.Attributes;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Transform/Position", 0)]
	public class LScrollSnapTransition_Transform_Position : ILScrollSnapTransition
	{
		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private bool _useLocalPosition = true;

		[SerializeField]
		private MinMaxAttribute _affectedOffsetRangeFromViewportCenter = new MinMaxAttribute(-1000f, 1000f);

		[SerializeField]
		private Vector2 _from = new Vector2(0f, 0f);

		[SerializeField]
		private Vector2 _to = new Vector2(0f, 0f);

		[SerializeField]
		private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public void OnTransition(float offsetFromViewportCenter)
		{
			float t = _curve.Evaluate(Mathf.InverseLerp(_affectedOffsetRangeFromViewportCenter.Min, _affectedOffsetRangeFromViewportCenter.Max, offsetFromViewportCenter));
			if (_useLocalPosition)
			{
				_transform.localPosition = Vector2.LerpUnclamped(_from, _to, t);
			}
			else
			{
				_transform.position = Vector2.LerpUnclamped(_from, _to, t);
			}
		}
	}
}
