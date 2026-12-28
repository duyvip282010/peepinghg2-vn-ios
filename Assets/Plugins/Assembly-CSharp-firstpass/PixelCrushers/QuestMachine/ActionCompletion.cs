using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ActionCompletion
	{
		public enum Mode
		{
			Message = 0,
			Counter = 1
		}

		[Tooltip("How the action is completed.")]
		[SerializeField]
		private Mode m_mode;

		[Tooltip("Required message sender.")]
		[SerializeField]
		private QuestMessageParticipant m_senderSpecifier;

		[Tooltip("Required message sender ID, or any sender if blank. Can also be {QUESTERID} or {QUESTGIVERID}. Sender must have a Quest Giver or Entity component.")]
		[SerializeField]
		private StringField m_senderID;

		[Tooltip("Required message target.")]
		[SerializeField]
		private QuestMessageParticipant m_targetSpecifier;

		[Tooltip("Required message target ID, or any target if blank. Can also be {QUESTERID} or {QUESTGIVERID}. Target must have a Quest Giver or Entity component.")]
		[SerializeField]
		private StringField m_targetID;

		[Tooltip("Require this message for completion.")]
		[SerializeField]
		private StringField m_message;

		[Tooltip("Required this message parameter for completion.")]
		[SerializeField]
		private StringField m_parameter;

		[Tooltip("Counter name. Entity name will be prefixed to counter name.")]
		[SerializeField]
		private StringField m_baseCounterName;

		[Tooltip("Initial value.")]
		[SerializeField]
		private int m_initialValue;

		[Tooltip("Min value.")]
		[SerializeField]
		private int m_minValue;

		[Tooltip("Max value.")]
		[SerializeField]
		private int m_maxValue = 100;

		[Tooltip("Required value. If mode is AtLeast, action will require at least this value. If mode is AtMost, action will require no more than this value.")]
		[SerializeField]
		private int m_requiredValue = 1;

		[Tooltip("Max value.")]
		[SerializeField]
		private CounterValueConditionMode m_counterValueMode;

		[Tooltip("How this counter updates it value.")]
		[SerializeField]
		private QuestCounterUpdateMode m_updateMode;

		[Tooltip("When Update Mode is Counter, these messages affect the counter value.")]
		[SerializeField]
		private List<QuestCounterMessageEvent> m_messageEventList = new List<QuestCounterMessageEvent>();

		public Mode mode
		{
			get
			{
				return m_mode;
			}
			set
			{
				m_mode = value;
			}
		}

		public QuestMessageParticipant senderSpecifier
		{
			get
			{
				return m_senderSpecifier;
			}
			set
			{
				m_senderSpecifier = value;
			}
		}

		public StringField senderID
		{
			get
			{
				return m_senderID;
			}
			set
			{
				m_senderID = value;
			}
		}

		public QuestMessageParticipant targetSpecifier
		{
			get
			{
				return m_targetSpecifier;
			}
			set
			{
				m_targetSpecifier = value;
			}
		}

		public StringField targetID
		{
			get
			{
				return m_targetID;
			}
			set
			{
				m_targetID = value;
			}
		}

		public StringField message
		{
			get
			{
				return m_message;
			}
			set
			{
				m_message = value;
			}
		}

		public StringField parameter
		{
			get
			{
				return m_parameter;
			}
			set
			{
				m_parameter = value;
			}
		}

		public StringField baseCounterName
		{
			get
			{
				return m_baseCounterName;
			}
			set
			{
				m_baseCounterName = value;
			}
		}

		public int initialValue
		{
			get
			{
				return m_initialValue;
			}
			set
			{
				m_initialValue = value;
			}
		}

		public int minValue
		{
			get
			{
				return m_minValue;
			}
			set
			{
				m_minValue = value;
			}
		}

		public int maxValue
		{
			get
			{
				return m_maxValue;
			}
			set
			{
				m_maxValue = value;
			}
		}

		public int requiredValue
		{
			get
			{
				return m_requiredValue;
			}
			set
			{
				m_requiredValue = value;
			}
		}

		public CounterValueConditionMode counterValueMode
		{
			get
			{
				return m_counterValueMode;
			}
			set
			{
				m_counterValueMode = value;
			}
		}

		public QuestCounterUpdateMode updateMode
		{
			get
			{
				return m_updateMode;
			}
			set
			{
				m_updateMode = value;
			}
		}

		public List<QuestCounterMessageEvent> messageEventList
		{
			get
			{
				return m_messageEventList;
			}
			set
			{
				m_messageEventList = value;
			}
		}
	}
}
