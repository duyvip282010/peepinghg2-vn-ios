using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("Graphic/Flash Color", 0)]
	public class TweenerSetting_Graphic_FlashColor : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private Graphic _graphic;

		[Tooltip("要切換的顏色。")]
		[SerializeField]
		private Color _colorChanged = Color.white;

		[Tooltip("閃爍次數。-1 的話為無限閃爍，記得要手動停止。")]
		[SerializeField]
		private int _flashTimes = 3;

		[Tooltip("閃爍方式。")]
		[SerializeField]
		private LoopType _flashType = LoopType.Yoyo;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			tweener = _graphic.DOColor(_colorChanged, duration).SetLoops(_flashTimes, _flashType);
			return tweener;
		}
	}
}
