using System;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGameArmSuccessEntry
	{
		[Tooltip("套用此成功動畫所需的淫亂度")]
		public int RequiredHornyValue;

		[Tooltip("成功時播放的手臂狀態名稱")]
		public string AnimationStateName;
	}
}
