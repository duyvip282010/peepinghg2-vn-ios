using System;
using FMODUnity;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGamePositionSettings
	{
		[Tooltip("解鎖此姿勢所需的淫亂度")]
		public int RequiredHornyValue;

		public PPTouchGameBodyPart TargetPart;

		public Sprite Icon;

		[Header("動畫")]
		public string IdleAnimationName;

		public string TouchedAnimationName;

		[Header("臉部表情覆寫 (選填)")]
		[Tooltip("勾選後，此體位在 touch 時會改用下方 Bool 驅動臉部 Animator，並暫停預設的表情流程；放開 LMB 後 Bool 會設回 false，由 Animator 連線回到預設流程。")]
		public bool OverrideFaceAnimation;

		[Tooltip("臉部 Animator (FaceAnimator / FaceCamAnimator) 的 Bool 參數名稱：touch 中為 true，放開為 false。")]
		public string FaceTouchBoolParam;

		[Header("音效")]
		[Tooltip("按住 LMB 期間持續播放、放開立刻切斷（STOP_IMMEDIATE）。\nFMOD event 有 loop region 最順；沒有的話播完會由程式重新 start（接縫處可能有一點空隙）。留空＝不播。")]
		public EventReference TouchLoopSfx;

		[Header("量表速率")]
		public float OrgasmGrowthRate;

		public float RunawayGrowthRate;

		[Header("高潮鏡頭覆寫 (選填)")]
		[Tooltip("勾選後，在此體位達到 Climax(成功)時，UpperCamAnimator 會改播下方指定動畫，取代預設的 OnSuccess 演出。")]
		public bool OverrideClimaxCamAnimation;

		[Tooltip("成功時要在 UpperCamAnimator 上播放的動畫 state 名稱。")]
		public string ClimaxCamAnimationName;
	}
}
