using System;
using LuXuan.Unity.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Graphic/Color", 0)]
	public class LScrollSnapTransition_Graphic_Color : ILScrollSnapTransition
	{
		[SerializeField]
		private Graphic _graphic;

		[SerializeField]
		private MinMaxAttribute _affectedOffsetRangeFromViewportCenter = new MinMaxAttribute(-1000f, 1000f);

		[SerializeField]
		private Color _from = Color.white;

		[SerializeField]
		private Color _to = Color.clear;

		[SerializeField]
		private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public void OnTransition(float offsetFromViewportCenter)
		{
			float t = _curve.Evaluate(Mathf.InverseLerp(_affectedOffsetRangeFromViewportCenter.Min, _affectedOffsetRangeFromViewportCenter.Max, offsetFromViewportCenter));
			_graphic.color = Color.Lerp(_from, _to, t);
		}
	}
}
