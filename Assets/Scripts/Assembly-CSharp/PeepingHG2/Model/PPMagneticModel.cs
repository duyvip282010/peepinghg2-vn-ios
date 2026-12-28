using System;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPMagneticModel
	{
		public string ID { get; private set; }

		public PPWeekday WeekDay { get; private set; }

		public PPTimeOfDay TimeOfDay { get; private set; }

		public Vector3 Position { get; private set; }

		public bool IsOutOfTimeslot { get; private set; }

		public bool HasTriggeredDialogue { get; private set; }

		public Vector3 HomePosition { get; private set; }

		public bool HasHomePosition { get; private set; }

		public event PPSimpleEvent OnDataChanged;

		public static PPMagneticModel Create(string id, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector3 position, bool isOutOfTimeslot, bool hasTriggeredDialogue)
		{
			return new PPMagneticModel(id, weekDay, timeOfDay, position, isOutOfTimeslot, hasTriggeredDialogue);
		}

		private PPMagneticModel(string id, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector3 position, bool isOutOfTimeslot, bool hasTriggeredDialogue)
		{
			ID = id;
			WeekDay = weekDay;
			TimeOfDay = timeOfDay;
			Position = position;
			IsOutOfTimeslot = isOutOfTimeslot;
			HasTriggeredDialogue = hasTriggeredDialogue;
		}

		public void UpdateData(PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector3 position, bool isOutOfTimeslot, bool hasTriggeredDialogue)
		{
			bool flag = false;
			if (WeekDay != weekDay || TimeOfDay != timeOfDay || Position != position || IsOutOfTimeslot != isOutOfTimeslot || HasTriggeredDialogue != hasTriggeredDialogue)
			{
				flag = true;
			}
			WeekDay = weekDay;
			TimeOfDay = timeOfDay;
			Position = position;
			IsOutOfTimeslot = isOutOfTimeslot;
			HasTriggeredDialogue = hasTriggeredDialogue;
			if (flag)
			{
				NotifyDataChanged();
			}
		}

		public void SetHomePosition(Vector3 homePosition)
		{
			HomePosition = homePosition;
			HasHomePosition = true;
		}

		public bool ResetToHome()
		{
			if (!HasHomePosition)
			{
				PPLog.Warning("磁鐵 " + ID + " 沒有記錄 home 位置，無法歸位（存檔建立後尚未開啟過冰箱頁）");
				return false;
			}
			if (Position == HomePosition && IsOutOfTimeslot)
			{
				return true;
			}
			Position = HomePosition;
			IsOutOfTimeslot = true;
			NotifyDataChanged();
			return true;
		}

		public void SetDialogueTriggered()
		{
			if (!HasTriggeredDialogue)
			{
				HasTriggeredDialogue = true;
				NotifyDataChanged();
			}
		}

		public void NotifyDataChanged()
		{
			OnDataChanged?.Invoke();
		}
	}
}
