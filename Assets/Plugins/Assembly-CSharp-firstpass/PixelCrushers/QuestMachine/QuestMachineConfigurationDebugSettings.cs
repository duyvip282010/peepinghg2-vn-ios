using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestMachineConfigurationDebugSettings
	{
		[Tooltip("Log verbose debugging info to the Console.")]
		[SerializeField]
		private bool m_debug;

		[Tooltip("Log verbose Message System info to the Console. To log Message System info only for a specific GameObject, add a Message System Logger component to the GameObject.")]
		[SerializeField]
		private bool m_debugMessageSystem;

		[Tooltip("Allow Quest Machine to throw exceptions without catching them. To also allow Message System listener exceptions to filter up without catching them, tick the checkbox below, too.")]
		[SerializeField]
		private bool m_allowExceptions;

		[Tooltip("Allow Message System listeners to throw exceptions without catching them.")]
		[SerializeField]
		private bool m_allowMessageSystemExceptions;

		[Tooltip("Log verbose Quest Generator info to the Console.")]
		[SerializeField]
		private bool m_debugQuestGenerator;

		public bool debug
		{
			get
			{
				return m_debug;
			}
			set
			{
				m_debug = value;
			}
		}

		public bool debugMessageSystem
		{
			get
			{
				return m_debugMessageSystem;
			}
			set
			{
				m_debugMessageSystem = value;
			}
		}

		public bool allowExceptions
		{
			get
			{
				return m_allowExceptions;
			}
			set
			{
				m_allowExceptions = value;
			}
		}

		public bool allowMessageSystemExceptions
		{
			get
			{
				return m_allowMessageSystemExceptions;
			}
			set
			{
				m_allowMessageSystemExceptions = value;
			}
		}

		public bool debugQuestGenerator
		{
			get
			{
				return m_debugQuestGenerator;
			}
			set
			{
				m_debugQuestGenerator = value;
			}
		}
	}
}
