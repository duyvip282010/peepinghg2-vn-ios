using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPCGAnimationBranch
	{
		public string Label;

		public List<PPClimaxCondition> Conditions = new List<PPClimaxCondition>();

		public List<string> Outfits = new List<string>();

		public List<string> OutfitVariants = new List<string>();
	}
}
