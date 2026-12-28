using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPShowCharacterCGSetting
	{
		public string CGId;

		public string Animation;

		public List<PPAnimationTrack> AdditionalAnimations = new List<PPAnimationTrack>();

		public bool HoldClearedTracksUntilMixEnd;

		public string Outfit;

		public string OutfitVariant;
	}
}
