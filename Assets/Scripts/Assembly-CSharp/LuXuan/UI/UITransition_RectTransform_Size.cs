using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("RectTransform/Size", 0)]
	public class UITransition_RectTransform_Size : IUITransition
	{
		public RectTransform rectTransform;

		public bool snapping;

		public float duration = 0.1f;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[Space]
		public bool isUpdateNormalSize;

		public Vector2 normalSize = Vector2.zero;

		[Space]
		public bool isUpdateHightlightedSize;

		public Vector2 hightlightedSize = Vector2.zero;

		[Space]
		public bool isUpdatePressedSize;

		public Vector2 pressedSize = Vector2.zero;

		[Space]
		public bool isUpdateSelectedSize;

		public Vector2 selectedSize = Vector2.zero;

		[Space]
		public bool isUpdateDisabledSize;

		public Vector2 disabledSize = Vector2.zero;

		private Vector2 toSize = Vector2.zero;

		private Tweener tweener;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				if (!isUpdateNormalSize)
				{
					return;
				}
				break;
			case UITranstionState.Highlighted:
				if (!isUpdateHightlightedSize)
				{
					return;
				}
				break;
			case UITranstionState.Pressed:
				if (!isUpdatePressedSize)
				{
					return;
				}
				break;
			case UITranstionState.Selected:
				if (!isUpdateSelectedSize)
				{
					return;
				}
				break;
			case UITranstionState.Disabled:
				if (!isUpdateDisabledSize)
				{
					return;
				}
				break;
			}
			switch (state)
			{
			case UITranstionState.Normal:
				toSize = normalSize;
				break;
			case UITranstionState.Highlighted:
				toSize = hightlightedSize;
				break;
			case UITranstionState.Pressed:
				toSize = pressedSize;
				break;
			case UITranstionState.Selected:
				toSize = selectedSize;
				break;
			case UITranstionState.Disabled:
				toSize = disabledSize;
				break;
			}
			if (instant)
			{
				rectTransform.sizeDelta = toSize;
			}
			else
			{
				tweener = rectTransform.DOSizeDelta(toSize, duration, snapping).SetEase(curve);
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
