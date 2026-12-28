using PeepingHG2.Event;

namespace PeepingHG2.Model
{
	public class PPGameTimeModel
	{
		public PPWeekday WeekDay { get; private set; }

		public PPTimeOfDay TimeOfDay { get; private set; }

		public event PPSimpleEvent OnTimeOfDayChanged;

		public event PPSimpleEvent OnWeekdayChanged;

		public static PPGameTimeModel Create()
		{
			return new PPGameTimeModel();
		}

		private PPGameTimeModel()
		{
			WeekDay = PPWeekday.Monday;
			TimeOfDay = PPTimeOfDay.Morning;
		}

		public void Reload(PPWeekday weekDay, PPTimeOfDay timeOfDay)
		{
			WeekDay = weekDay;
			TimeOfDay = timeOfDay;
		}

		public void NotifyTimeOfDayChanged()
		{
			OnTimeOfDayChanged?.Invoke();
		}

		public void NotifyWeekdayChanged()
		{
			OnWeekdayChanged?.Invoke();
		}

		public void AdvanceTime()
		{
			switch (TimeOfDay)
			{
			case PPTimeOfDay.Morning:
				TimeOfDay = PPTimeOfDay.Afternoon;
				break;
			case PPTimeOfDay.Afternoon:
				TimeOfDay = PPTimeOfDay.Evening;
				break;
			case PPTimeOfDay.Evening:
				TimeOfDay = PPTimeOfDay.Night;
				break;
			case PPTimeOfDay.Night:
				TimeOfDay = PPTimeOfDay.Morning;
				AdvanceWeekday();
				break;
			}
			NotifyTimeOfDayChanged();
		}

		public void AdvanceWeekday()
		{
			int num = (int)(WeekDay + 1);
			if (num >= 7)
			{
				WeekDay = PPWeekday.Monday;
			}
			else
			{
				WeekDay = (PPWeekday)num;
			}
			NotifyWeekdayChanged();
		}

		public void JumpToTimeOfDay(PPTimeOfDay timeOfDay)
		{
			TimeOfDay = timeOfDay;
			NotifyTimeOfDayChanged();
		}

		public void JumpToWeekday(PPWeekday weekday)
		{
			WeekDay = weekday;
			NotifyWeekdayChanged();
		}

		public void JumpTo(PPWeekday weekday, PPTimeOfDay timeOfDay)
		{
			bool flag = WeekDay != weekday;
			bool flag2 = TimeOfDay != timeOfDay;
			WeekDay = weekday;
			TimeOfDay = timeOfDay;
			if (flag)
			{
				NotifyWeekdayChanged();
			}
			if (flag2)
			{
				NotifyTimeOfDayChanged();
			}
		}
	}
}
