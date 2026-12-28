using System;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	[Serializable]
	public struct MagneticSnapPair
	{
		public string MagnetID;

		public PPWeekday WeekDay;

		public PPTimeOfDay TimeOfDay;

		public string DialogueID;

		[Tooltip("選填。磁鐵放在此格時加上這個條件，移走時自動移除（party 觸發條件用這個）")]
		public string ConditionId;
	}
}
