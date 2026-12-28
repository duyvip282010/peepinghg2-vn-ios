using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHTransitionStep
	{
		public List<PPFreeHTransitionTrack> Tracks = new List<PPFreeHTransitionTrack>();

		public float Duration;
	}
}
