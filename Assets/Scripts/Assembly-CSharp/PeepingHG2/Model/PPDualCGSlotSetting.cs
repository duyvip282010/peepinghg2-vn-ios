using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDualCGSlotSetting
	{
		public string CGId;

		public string Animation;

		public bool IsLoop = true;

		[Range(0f, 1f)]
		public float FocusNormalizedX = 0.5f;

		public List<PPAnimationTrack> AdditionalAnimations = new List<PPAnimationTrack>();
	}
}
