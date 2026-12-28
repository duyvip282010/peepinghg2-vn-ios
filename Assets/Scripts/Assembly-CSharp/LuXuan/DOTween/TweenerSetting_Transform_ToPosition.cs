using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("Transform/To Position", 0)]
	public class TweenerSetting_Transform_ToPosition : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private Transform _transform;

		[Tooltip("是否要移動全球座標。")]
		[SerializeField]
		private bool _global;

		[Tooltip("目標要移動到的座標。")]
		[SerializeField]
		private Vector3 _targetPos;

		[Tooltip("是否要將值貼齊整數。")]
		[SerializeField]
		private bool _snapping;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			tweener = ((!_global) ? _transform.DOLocalMove(_targetPos, duration, _snapping) : _transform.DOMove(_targetPos, duration, _snapping));
			return tweener;
		}
	}
}
