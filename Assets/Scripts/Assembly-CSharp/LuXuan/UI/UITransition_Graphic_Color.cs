using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Graphic/Color", 0)]
	public class UITransition_Graphic_Color : IUITransition
	{
		public Graphic graphic;

		public float duration = 0.1f;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public Color normalColor = Color.white;

		public Color hightlightedColor = Color.white;

		public Color pressedColor = new Color(0.6f, 0.6f, 0.6f, 1f);

		public Color selectedColor = new Color(0.8f, 0.8f, 0.8f, 1f);

		public Color disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		private Color toColor = Color.white;

		private Tweener tweener;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toColor = normalColor;
				break;
			case UITranstionState.Highlighted:
				toColor = hightlightedColor;
				break;
			case UITranstionState.Pressed:
				toColor = pressedColor;
				break;
			case UITranstionState.Selected:
				toColor = selectedColor;
				break;
			case UITranstionState.Disabled:
				toColor = disabledColor;
				break;
			}
			if (instant)
			{
				graphic.color = toColor;
			}
			else
			{
				tweener = graphic.DOColor(toColor, duration).SetEase(curve);
			}
		}

		public void KillTransition(bool killAfterCompleted)
		{
			if (tweener.IsActive())
			{
				tweener.Kill(killAfterCompleted);
			}
		}
	}
}
