using System;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGameFaceConfig
	{
		[Tooltip("啟動此組表情設定所需的淫亂度")]
		public int RequiredHornyValue;

		public PPTouchGameFaceAnimationEntry[] FaceAnimations;
	}
}
