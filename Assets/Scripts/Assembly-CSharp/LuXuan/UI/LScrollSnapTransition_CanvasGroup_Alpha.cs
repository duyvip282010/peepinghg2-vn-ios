using System;
using LuXuan.Unity.Attributes;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("CanvasGroup/Alpha", 0)]
	public class LScrollSnapTransition_CanvasGroup_Alpha : ILScrollSnapTransition
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private MinMaxAttribute _affectedOffsetRangeFromViewportCenter = new MinMaxAttribute(-1000f, 1000f);

		[SerializeField]
		private float _from;

		[SerializeField]
		private float _to = 1f;

		[SerializeField]
		private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public void OnTransition(float offsetFromViewportCenter)
		{
			float t = _curve.Evaluate(Mathf.InverseLerp(_affectedOffsetRangeFromViewportCenter.Min, _affectedOffsetRangeFromViewportCenter.Max, offsetFromViewportCenter));
			_canvasGroup.alpha = Mathf.Lerp(_from, _to, t);
		}
	}
}
