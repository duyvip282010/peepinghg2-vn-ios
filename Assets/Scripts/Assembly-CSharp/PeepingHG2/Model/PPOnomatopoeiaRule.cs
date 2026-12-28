using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPOnomatopoeiaRule
	{
		public List<PPClimaxCondition> Conditions = new List<PPClimaxCondition>();

		public List<PPOnomatopoeiaPick> Pool = new List<PPOnomatopoeiaPick>();
	}
}
