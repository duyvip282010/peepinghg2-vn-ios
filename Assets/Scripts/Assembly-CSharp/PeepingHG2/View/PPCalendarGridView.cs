using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPCalendarGridView : MonoBehaviour
	{
		[SerializeField]
		private PPWeekday m_WeekDay;

		[SerializeField]
		private PPTimeOfDay m_TimeOfDay;

		public PPWeekday WeekDay => m_WeekDay;

		public PPTimeOfDay TimeOfDay => m_TimeOfDay;

		public RectTransform RectTransform => (RectTransform)transform;

		private void OnValidate()
		{
			gameObject.name = $"Grid_{m_WeekDay}_{m_TimeOfDay}";
		}
	}
}
