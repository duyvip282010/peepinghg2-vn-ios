using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.UI
{
	[Serializable]
	[AddTypeMenu("Transform/Scale", 0)]
	public class UITransition_Transform_Scale : IUITransition
	{
		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private float _duration = 0.1f;

		[SerializeField]
		private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[SerializeField]
		private Vector3 _normalScale = Vector3.one;

		[SerializeField]
		private Vector3 _hightlightedScale = Vector3.one;

		[SerializeField]
		private Vector3 _pressedScale = Vector3.one;

		[SerializeField]
		private Vector3 _selectedScale = Vector3.one;

		[SerializeField]
		private Vector3 _disabledScale = Vector3.one;

		private Vector3 _toScale;

		private Tweener _tweener;

		public void DoTransition(Selectable_LuXuan selectable, UITranstionState state, bool instant)
		{
			switch (state)
			{
			case UITranstionState.Normal:
				_toScale = _normalScale;
				break;
			case UITranstionState.Highlighted:
				_toScale = _hightlightedScale;
				break;
			case UITranstionState.Pressed:
				_toScale = _pressedScale;
				break;
			case UITranstionState.Selected:
				_toScale = _selectedScale;
				break;
			case UITranstionState.Disabled:
				_toScale = _disabledScale;
				break;
			}
			if (instant)
			{
				_transform.localScale = _toScale;
			}
			else
			{
				_tweener = _transform.DOScale(_toScale, _duration).SetEase(_curve);
			}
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
