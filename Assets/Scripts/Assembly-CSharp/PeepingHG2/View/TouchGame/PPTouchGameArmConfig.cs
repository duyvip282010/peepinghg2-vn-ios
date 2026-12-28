using System;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGameArmConfig
	{
		[Tooltip("手臂待機狀態名稱（放開 LMB、以及打字暫停時的基礎狀態）")]
		public string IdleStateName;

		[Tooltip("手臂觸摸狀態名稱（按住 LMB 時播放）")]
		public string TouchedStateName;

		[Tooltip("遊戲清除時依淫亂度選擇的手臂成功動畫：取門檻 <= 當前淫亂度 之中最高者。")]
		public PPTouchGameArmSuccessEntry[] SuccessAnimations;
	}
}
