using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ActionText
	{
		[Tooltip("Text to use when the task is active. Optionally specify message to send when node becomes active; use ':' to separate message and parameter.")]
		[SerializeField]
		private ActionStateText m_activeText = new ActionStateText();

		[Tooltip("Text to use when the task is complete. Optionally specify message to send when node is completed; use ':' to separate message and parameter.")]
		[SerializeField]
		private ActionStateText m_completedText = new ActionStateText();

		[SerializeField]
		private StringField m_successText;

		public ActionStateText activeText
		{
			get
			{
				return m_activeText;
			}
			set
			{
				m_activeText = value;
			}
		}

		public ActionStateText completedText
		{
			get
			{
				return m_completedText;
			}
			set
			{
				m_completedText = value;
			}
		}

		public StringField successText
		{
			get
			{
				return m_successText;
			}
			set
			{
				m_successText = value;
			}
		}
	}
}
