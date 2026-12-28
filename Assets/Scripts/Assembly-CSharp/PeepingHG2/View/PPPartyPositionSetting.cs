using System;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public class PPPartyPositionSetting
	{
		[Tooltip("體位按鈕圖示")]
		public Sprite Icon;

		[Tooltip("Active 循環動畫的 Animator state 名稱")]
		public string ActiveStateName;

		[Tooltip("Climax 動畫（完整播放一次）的 Animator state 名稱")]
		public string ClimaxStateName;

		[Tooltip("PostClimax 循環動畫的 Animator state 名稱")]
		public string PostClimaxStateName;

		[Tooltip("Climax 動畫長度（秒）。<=0 時自動讀取 Animator state 的 clip 長度")]
		public float ClimaxDurationOverride;
	}
}
