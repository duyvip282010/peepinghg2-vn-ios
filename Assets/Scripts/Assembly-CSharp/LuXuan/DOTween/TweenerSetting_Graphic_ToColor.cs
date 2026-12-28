using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("Graphic/To Color", 0)]
	public class TweenerSetting_Graphic_ToColor : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private Graphic _graphic;

		[Tooltip("要變成的顏色。")]
		[SerializeField]
		private Color _colorChanged = Color.white;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			tweener = _graphic.DOColor(_colorChanged, duration);
			return tweener;
		}
	}
}
