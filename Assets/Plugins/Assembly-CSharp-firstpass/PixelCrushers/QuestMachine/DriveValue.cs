using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class DriveValue
	{
		[SerializeField]
		private Drive m_drive;

		[Range(-100f, 100f)]
		[SerializeField]
		private float m_value;

		public Drive drive
		{
			get
			{
				return m_drive;
			}
			set
			{
				m_drive = value;
			}
		}

		public float value
		{
			get
			{
				return m_value;
			}
			set
			{
				m_value = value;
			}
		}

		public DriveValue()
		{
		}

		public DriveValue(Drive drive, float value)
		{
			m_drive = drive;
			m_value = value;
		}

		public DriveValue(DriveValue other)
		{
			if (other != null)
			{
				m_drive = other.drive;
				m_value = other.value;
			}
		}
	}
}
