using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public abstract class PPTimeReactiveView : MonoBehaviour
	{
		protected PPGameTimeManager _timeManager;

		protected bool _isInitialized;

		public virtual void Init(PPGameTimeManager timeManager)
		{
			_timeManager = timeManager;
			_timeManager.OnTimeOfDayChanged += UpdateView;
			_timeManager.OnWeekdayChanged += UpdateView;
			_isInitialized = true;
			UpdateView();
		}

		protected virtual void OnDestroy()
		{
			if (_isInitialized)
			{
				_timeManager.OnTimeOfDayChanged -= UpdateView;
				_timeManager.OnWeekdayChanged -= UpdateView;
			}
		}

		public void UpdateView()
		{
			if (_isInitialized)
			{
				PPTimeOfDay timeOfDay = _timeManager.GameTime.TimeOfDay;
				PPWeekday weekDay = _timeManager.GameTime.WeekDay;
				OnTimeUpdate(timeOfDay, weekDay);
			}
		}

		protected abstract void OnTimeUpdate(PPTimeOfDay timeOfDay, PPWeekday weekday);
	}
}
