using System.Collections.Generic;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPTimeReactive_Activator : PPTimeReactiveView
	{
		[Header("Activation Settings")]
		[SerializeField]
		protected List<PPTimeOfDay> _activeTimes = new List<PPTimeOfDay>
		{
			PPTimeOfDay.Morning,
			PPTimeOfDay.Afternoon,
			PPTimeOfDay.Evening,
			PPTimeOfDay.Night
		};

		[SerializeField]
		protected List<PPWeekday> _activeWeekdays = new List<PPWeekday>
		{
			PPWeekday.Monday,
			PPWeekday.Tuesday,
			PPWeekday.Wednesday,
			PPWeekday.Thursday,
			PPWeekday.Friday,
			PPWeekday.Saturday,
			PPWeekday.Sunday
		};

		protected override void OnTimeUpdate(PPTimeOfDay timeOfDay, PPWeekday weekday)
		{
			bool flag = _activeTimes.Count == 0 || _activeTimes.Contains(timeOfDay);
			bool flag2 = _activeWeekdays.Count == 0 || _activeWeekdays.Contains(weekday);
			gameObject.SetActive(flag & flag2);
		}
	}
}
