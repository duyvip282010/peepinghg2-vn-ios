using System;
using DG.Tweening;
using UnityEngine;

namespace LuXuan.DOTween
{
	[Serializable]
	[AddTypeMenu("CanvasGroup/To Alpha", 0)]
	public class TweenerSetting_CanvasGroup_ToAlpha : TweenerSettingBase
	{
		[Tooltip("受到影響的組件。")]
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[Tooltip("要變成的 Alpha。")]
		[SerializeField]
		private float _alphaChanged;

		protected override Tweener OnPlay(Tweener tweener, float duration)
		{
			tweener = _canvasGroup.DOFade(_alphaChanged, duration);
			return tweener;
		}
	}
}
