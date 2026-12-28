using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Graphic/Color", 0)]
	public class LToggleTransition_Graphic_Color : IToggleTransition
	{
		public Graphic graphic;

		public float duration = 0.1f;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public Color onColor = Color.white;

		public Color offColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		public Color hoverOnColor = new Color(0.9f, 0.9f, 0.9f, 1f);

		public Color hoverOffColor = new Color(0.7f, 0.7f, 0.7f, 1f);

		public Color disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

		[Tooltip("要不要在按住時變色？關掉時按住維持原本顏色（舊資料預設）。")]
		public bool usePressed;

		public Color pressedOnColor = new Color(0.8f, 0.8f, 0.8f, 1f);

		public Color pressedOffColor = new Color(0.6f, 0.6f, 0.6f, 1f);

		private Color _toColor = Color.white;

		private Tweener _tweener;

		public void DoTransition(ToggleTranstionState state, bool instant)
		{
			switch (state)
			{
			case ToggleTranstionState.On:
				_toColor = onColor;
				break;
			case ToggleTranstionState.Off:
				_toColor = offColor;
				break;
			case ToggleTranstionState.HoverOn:
				_toColor = hoverOnColor;
				break;
			case ToggleTranstionState.HoverOff:
				_toColor = hoverOffColor;
				break;
			case ToggleTranstionState.DisabledOn:
			case ToggleTranstionState.DisabledOff:
				_toColor = disabledColor;
				break;
			case ToggleTranstionState.PressedOn:
				if (!usePressed)
				{
					return;
				}
				_toColor = pressedOnColor;
				break;
			case ToggleTranstionState.PressedOff:
				if (!usePressed)
				{
					return;
				}
				_toColor = pressedOffColor;
				break;
			}
			if (instant)
			{
				graphic.canvasRenderer.SetColor(_toColor);
				return;
			}
			Color fromColor = graphic.canvasRenderer.GetColor();
			_tweener = DG.Tweening.DOTween.To(() => fromColor, (Color x) =>
			{
				fromColor = x;
			}, _toColor, duration).SetEase(curve).OnUpdate(() =>
			{
				graphic.canvasRenderer.SetColor(fromColor);
			});
		}

		public void KillTransition(bool killAfterCompleted)
		{
			if (_tweener.IsActive())
			{
				_tweener.Kill(killAfterCompleted);
			}
		}
	}
}
