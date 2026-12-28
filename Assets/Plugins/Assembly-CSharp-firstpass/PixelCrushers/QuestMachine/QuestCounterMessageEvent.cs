using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestCounterMessageEvent
	{
		public enum Operation
		{
			ModifyByMessageValue = 0,
			SetToMessageValue = 1,
			ModifyByLiteralValue = 2,
			SetToLiteralValue = 3
		}

		[Tooltip("Required message sender.")]
		[SerializeField]
		private QuestMessageParticipant m_senderSpecifier;

		[Tooltip("Required message sender ID, or any sender if blank. Can also be {QUESTERID} or {QUESTGIVERID}. Sender must have a Quest Giver or Entity component.")]
		[SerializeField]
		private StringField m_senderID;

		[Tooltip("Required message target.")]
		[SerializeField]
		private QuestMessageParticipant m_targetSpecifier;

		[Tooltip("ID of message target. Can also be {QUESTERID} or {QUESTGIVERID}. Leave blank to listen for any target.")]
		[SerializeField]
		private StringField m_targetID;

		[SerializeField]
		private StringField m_message;

		[SerializeField]
		private StringField m_parameter;

		[SerializeField]
		private Operation m_operation;

		[SerializeField]
		private int m_literalValue;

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
				return QuestMachineTags.GetIDBySpecifier(senderSpecifier, m_senderID);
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
				return QuestMachineTags.GetIDBySpecifier(targetSpecifier, m_targetID);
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

		public Operation operation
		{
			get
			{
				return m_operation;
			}
			set
			{
				m_operation = value;
			}
		}

		public int literalValue
		{
			get
			{
				return m_literalValue;
			}
			set
			{
				m_literalValue = value;
			}
		}

		public QuestCounterMessageEvent()
		{
		}

		public QuestCounterMessageEvent(StringField targetID, StringField message, StringField parameter, Operation operation, int literalValue)
		{
			m_targetID = targetID;
			m_message = message;
			m_parameter = parameter;
			m_operation = operation;
			m_literalValue = literalValue;
		}

		public QuestCounterMessageEvent(QuestMessageParticipant senderSpecifier, StringField senderID, QuestMessageParticipant targetSpecifier, StringField targetID, StringField message, StringField parameter, Operation operation, int literalValue)
		{
			m_senderSpecifier = senderSpecifier;
			m_senderID = senderID;
			m_targetSpecifier = targetSpecifier;
			m_targetID = targetID;
			m_message = message;
			m_parameter = parameter;
			m_operation = operation;
			m_literalValue = literalValue;
		}
	}
}
