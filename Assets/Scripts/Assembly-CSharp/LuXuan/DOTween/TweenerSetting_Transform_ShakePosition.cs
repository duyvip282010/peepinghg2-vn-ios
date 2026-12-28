using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("Transform/Shake Position", 0)]
	public class TweenerSetting_Transform_ShakePosition : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private Transform _transform;

		[Tooltip("震動的強度。")]
		[SerializeField]
		private Vector3 _strength = Vector3.one;

		[Tooltip("震動的速度。")]
		[SerializeField]
		private int _vibrato = 20;

		[Tooltip("震動隨機程度 (0 到 180 - 高於 90 的值效果有點糟，小心使用)。設為 0 將會沿著單一方向震動。")]
		[SerializeField]
		private float _randomness = 45f;

		[Tooltip("是否要將值貼齊整數。")]
		[SerializeField]
		private bool _snapping;

		[Tooltip("如果為 true，則震動將在動畫的持續時間內自動平滑淡出，否則不會。")]
		[SerializeField]
		private bool _fadeOut = true;

		[Tooltip("隨機震動的模式。）")]
		[SerializeField]
		private ShakeRandomnessMode _randomnessMode = ShakeRandomnessMode.Harmonic;

		[Tooltip("循環次數。-1 的話為無限循環，記得要手動停止。")]
		[SerializeField]
		private int _loopTimes = 1;

		[Tooltip("循環方式。")]
		[SerializeField]
		private LoopType _loopType;

		private Vector3 _originalLocalPosition;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			_originalLocalPosition = _transform.localPosition;
			tweener = _transform.DOShakePosition(duration, _strength, _vibrato, _randomness, _snapping, _fadeOut, _randomnessMode);
			tweener.SetLoops(_loopTimes, _loopType);
			return tweener;
		}

		protected override Tweener OnStop(Tweener tweener)
		{
			if (_loopTimes == -1)
			{
				_transform.localPosition = _originalLocalPosition;
			}
			return tweener;
		}
	}
}
