using System;
using UnityEngine;

namespace PeepingHG2.View.TouchGame
{
	[Serializable]
	public struct PPTouchGameFaceAnimationEntry
	{
		[Range(0f, 100f)]
		public float OrgasmThreshold;

		public string AnimationName;
	}
}
