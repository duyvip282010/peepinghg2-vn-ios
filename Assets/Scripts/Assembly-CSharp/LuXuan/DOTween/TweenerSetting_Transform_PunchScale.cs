using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("Transform/Punch Scale", 0)]
	public class TweenerSetting_Transform_PunchScale : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private Transform _transform;

		[Tooltip("Punch 時要增加的大小。")]
		[SerializeField]
		private Vector3 _scaleAdded = new Vector3(0.15f, 0.15f, 0.15f);

		[Tooltip("Punch 時的頻率。預設為 10。")]
		[SerializeField]
		private int _vibrato = 10;

		[Tooltip("Punch 時的彈性。1 為最彈，0 則是只會在初始跟最終值來回跳。")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _elasticity = 1f;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			tweener = _transform.DOPunchScale(_scaleAdded, duration, _vibrato, _elasticity);
			return tweener;
		}
	}
}
