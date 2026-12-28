using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPOnomatopoeiaMotion
	{
		[Tooltip("一個字從出現到消失的秒數")]
		public float Lifetime = 1.2f;

		[Tooltip("從起點往上飛的高度（畫布像素，640×360）")]
		public float PeakHeight = 24f;

		[Tooltip("飛到最高點花的秒數；之後依同樣的重力落下")]
		public float TimeToPeak = 0.45f;

		[Tooltip("水平速度範圍（畫布像素／秒），每個字在範圍內隨機，方向隨機左或右")]
		public Vector2 HorizontalSpeed = new Vector2(8f, 30f);

		[Tooltip("整體大小倍率（1＝素材原尺寸）")]
		public float BaseScale = 1f;

		[Tooltip("縮放曲線（乘上整體大小）：預設小 → 大 → 小")]
		public AnimationCurve Scale = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.15f, 1.15f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0.6f));

		[Tooltip("透明度曲線：預設頭 10% 淡入、最後 30% 淡出")]
		public AnimationCurve Alpha = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.1f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f));
	}
}
