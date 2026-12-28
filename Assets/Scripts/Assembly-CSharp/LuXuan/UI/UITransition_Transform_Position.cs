using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Transform/Position", 0)]
	public class UITransition_Transform_Position : IUITransition
	{
		public Transform transform;

		public bool global;

		public bool snapping;

		public float duration = 0.1f;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public Vector3 normalPosition = Vector3.zero;

		public Vector3 hightlightedPosition = Vector3.zero;

		public Vector3 pressedPosition = Vector3.zero;

		public Vector3 selectedPosition = Vector3.zero;

		public Vector3 disabledPosition = Vector3.zero;

		private Vector3 toPos = Vector3.zero;

		private Tweener tweener;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				toPos = normalPosition;
				break;
			case UITranstionState.Highlighted:
				toPos = hightlightedPosition;
				break;
			case UITranstionState.Pressed:
				toPos = pressedPosition;
				break;
			case UITranstionState.Selected:
				toPos = selectedPosition;
				break;
			case UITranstionState.Disabled:
				toPos = disabledPosition;
				break;
			}
			if (instant)
			{
				if (global)
				{
					transform.position = toPos;
				}
				else
				{
					transform.localPosition = toPos;
				}
			}
			else if (global)
			{
				tweener = transform.DOMove(toPos, duration, snapping).SetEase(curve);
			}
			else
			{
				tweener = transform.DOLocalMove(toPos, duration, snapping).SetEase(curve);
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
