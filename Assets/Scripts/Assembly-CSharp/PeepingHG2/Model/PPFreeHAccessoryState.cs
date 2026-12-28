using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHAccessoryState
	{
		public Sprite Icon;

		public string AnimationName;

		public List<PPFreeHPositionTransition> Transitions = new List<PPFreeHPositionTransition>();
	}
}
