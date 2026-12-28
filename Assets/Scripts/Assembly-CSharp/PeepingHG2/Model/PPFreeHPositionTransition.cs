using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHPositionTransition
	{
		public int FromPosition = -1;

		public float MixDuration = -1f;

		public List<PPFreeHTransitionStep> Steps = new List<PPFreeHTransitionStep>();
	}
}
