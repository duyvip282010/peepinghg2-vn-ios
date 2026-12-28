using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Transform/Position", 0)]
	public class LToggleTransition_Transform_Position : IToggleTransition
	{
		public Transform transform;

		public bool global;

		public bool snapping;

		public float duration = 0.1f;

		public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public Vector3 onPosition = Vector3.zero;

		public Vector3 offPosition = Vector3.zero;

		public Vector3 hoverOnPosition = Vector3.zero;

		public Vector3 hoverOffPosition = Vector3.zero;

		public Vector3 disabledPosition = Vector3.zero;

		[Tooltip("要不要在按住時移動？關掉時按住維持原位（舊資料預設）。")]
		public bool usePressed;

		public Vector3 pressedOnPosition = Vector3.zero;

		public Vector3 pressedOffPosition = Vector3.zero;

		private Vector3 toPos = Vector3.zero;

		private Tweener tweener;

		public void DoTransition(ToggleTranstionState state, bool instant)
		{
			switch (state)
			{
			case ToggleTranstionState.On:
				toPos = onPosition;
				break;
			case ToggleTranstionState.Off:
				toPos = offPosition;
				break;
			case ToggleTranstionState.HoverOn:
				toPos = hoverOnPosition;
				break;
			case ToggleTranstionState.HoverOff:
				toPos = hoverOffPosition;
				break;
			case ToggleTranstionState.DisabledOn:
			case ToggleTranstionState.DisabledOff:
				toPos = disabledPosition;
				break;
			case ToggleTranstionState.PressedOn:
				if (!usePressed)
				{
					return;
				}
				toPos = pressedOnPosition;
				break;
			case ToggleTranstionState.PressedOff:
				if (!usePressed)
				{
					return;
				}
				toPos = pressedOffPosition;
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
