using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class DriveAlignmentUrgencyFunction : UrgencyFunction
	{
		[Tooltip("Multiply the urgency by the value of this curve, where the keys indicate the number of entities the observer is aware of.")]
		[SerializeField]
		private AnimationCurve m_entityCountMultiplier = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f), new Keyframe(10f, 10f), new Keyframe(50f, 20f));

		public AnimationCurve entityCountMultiplier
		{
			get
			{
				return m_entityCountMultiplier;
			}
			set
			{
				m_entityCountMultiplier = value;
			}
		}

		public override string typeName => "By Drive Alignment";

		public override float Compute(WorldModel worldModel)
		{
			if (worldModel == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model is null.");
			}
			else if (worldModel.observer == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model observer is null.");
			}
			else if (worldModel.observer.entityType == null)
			{
				Debug.LogError("Quest Machine: Observer's entity type is null. Do you need to assign an entity type to it?");
			}
			else if (worldModel.observed == null)
			{
				Debug.LogError("Quest Machine: Internal error - world model observed entity is null.");
			}
			else
			{
				if (!(worldModel.observed.entityType == null))
				{
					return GetDriveAlignment(worldModel.observer.entityType.driveValues, worldModel.observed.entityType.driveValues);
				}
				Debug.LogError("Quest Machine: Observed entity's entity type is null. Do you need to assign an entity type to it?");
			}
			return 0f;
		}

		private float GetDriveAlignment(List<DriveValue> observerDriveValues, List<DriveValue> observedDriveValues)
		{
			if (observerDriveValues == null || observedDriveValues == null)
			{
				return 0f;
			}
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < observedDriveValues.Count; i++)
			{
				DriveValue driveValue = observedDriveValues[i];
				if (driveValue != null && !(driveValue.drive == null))
				{
					DriveValue driveValue2 = LookupDriveValue(observerDriveValues, driveValue.drive);
					if (driveValue2 != null)
					{
						float num3 = Mathf.Abs(driveValue.value - driveValue2.value);
						float num4 = (200f - num3) / 200f;
						num += num4;
						num2++;
					}
				}
			}
			if (num2 != 0)
			{
				return num / (float)num2;
			}
			return 0f;
		}

		private DriveValue LookupDriveValue(List<DriveValue> driveValues, Drive drive)
		{
			if (drive == null || driveValues == null)
			{
				return null;
			}
			for (int i = 0; i < driveValues.Count; i++)
			{
				DriveValue driveValue = driveValues[i];
				if (driveValue != null && driveValue.drive == drive)
				{
					return driveValue;
				}
			}
			return null;
		}
	}
}
