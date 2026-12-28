using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCGOnomatopoeiaSetting
	{
		public bool Enabled;

		public List<PPOnomatopoeiaPick> Pool = new List<PPOnomatopoeiaPick>();

		public List<PPOnomatopoeiaRule> Rules = new List<PPOnomatopoeiaRule>();

		[Tooltip("兩個字之間的間隔秒數（最小, 最大），每次隨機")]
		public Vector2 Interval = new Vector2(0.6f, 1.4f);

		[Tooltip("畫面上同時最多幾個字；滿了就等前面的消失")]
		public int MaxCount = 4;

		[Tooltip("出生範圍，畫布像素（640×360），原點左上、+Y 向下（跟次要 HCG 遮罩範圍同一套）。整個字含往上拋的高度都會留在範圍裡")]
		public Rect SpawnArea = new Rect(16f, 16f, 608f, 328f);

		[Tooltip("FreeH 中依速度滑桿加快出字：滑桿拉滿時頻率 × FastRateMultiplier")]
		public bool SliderAffectsRate = true;

		public float FastRateMultiplier = 2f;

		[Tooltip("不勾＝用素材庫的預設運動")]
		public bool OverrideMotion;

		public PPOnomatopoeiaMotion Motion = new PPOnomatopoeiaMotion();
	}
}
