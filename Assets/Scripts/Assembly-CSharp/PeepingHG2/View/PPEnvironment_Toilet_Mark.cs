using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPEnvironment_Toilet_Mark : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_MorningMarkObj;

		[SerializeField]
		private GameObject m_NightMark;

		public void Init()
		{
			Singleton<PPMainApplication>.Instance.GameTimeManager.OnTimeOfDayChanged += HandleTimeOfDayChanged;
			HandleTimeOfDayChanged();
		}

		private void HandleTimeOfDayChanged()
		{
			PPTimeOfDay timeOfDay = Singleton<PPMainApplication>.Instance.GameTimeManager.GameTime.TimeOfDay;
			bool flag = timeOfDay == PPTimeOfDay.Evening || timeOfDay == PPTimeOfDay.Night;
			m_MorningMarkObj.SetActive(!flag);
			m_NightMark.SetActive(flag);
		}
	}
}
