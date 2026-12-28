using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPClimaxEntry
	{
		public List<PPClimaxTrack> ClimaxTracks = new List<PPClimaxTrack>();

		public List<PPClimaxTrack> AfterglowTracks = new List<PPClimaxTrack>();
	}
}
