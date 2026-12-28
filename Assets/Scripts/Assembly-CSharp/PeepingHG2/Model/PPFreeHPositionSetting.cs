using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHPositionSetting
	{
		public Sprite Icon;

		public List<PPFreeHTrackSpeedSetting> TrackSpeeds = new List<PPFreeHTrackSpeedSetting>();

		public bool SyncSecondaryHCG;

		public bool HideClimaxButton;

		public List<PPFreeHPositionTransition> Transitions = new List<PPFreeHPositionTransition>();
	}
}
