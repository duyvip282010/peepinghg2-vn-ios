using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class Motive
	{
		[StringFieldTextArea(true)]
		[SerializeField]
		private StringField m_text;

		[SerializeField]
		private DriveValue[] m_driveValues = new DriveValue[0];

		public StringField text
		{
			get
			{
				return m_text;
			}
			set
			{
				m_text = value;
			}
		}

		public DriveValue[] driveValues
		{
			get
			{
				return m_driveValues;
			}
			set
			{
				m_driveValues = value;
			}
		}
	}
}
