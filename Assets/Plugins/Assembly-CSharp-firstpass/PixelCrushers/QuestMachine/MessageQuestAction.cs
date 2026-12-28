using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class MessageQuestAction : QuestAction
	{
		[Tooltip("Required message sender.")]
		[SerializeField]
		private QuestMessageParticipant m_senderSpecifier = QuestMessageParticipant.QuestGiver;

		[Tooltip("ID of message sender. Can also be {QUESTERID} or {QUESTGIVERID}. If blank, uses quest giver's ID.")]
		[SerializeField]
		private StringField m_senderID = new StringField();

		[Tooltip("Required message target.")]
		[SerializeField]
		private QuestMessageParticipant m_targetSpecifier;

		[Tooltip("ID of message target. Can also be {QUESTERID} or {QUESTGIVERID}. Leave blank to broadcast to all listeners.")]
		[SerializeField]
		private StringField m_targetID = new StringField();

		[Tooltip("Message to send.")]
		[SerializeField]
		private StringField m_message;

		[Tooltip("Parameter to send with message.")]
		[SerializeField]
		private StringField m_parameter;

		[Tooltip("Optional value to pass with message.")]
		[SerializeField]
		private MessageValue m_value = new MessageValue();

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
				if (senderSpecifier == QuestMessageParticipant.QuestGiver || StringField.IsNullOrEmpty(m_senderID) || StringField.GetStringValue(m_senderID) == "{QUESTGIVER}")
				{
					if (!(quest != null))
					{
						return null;
					}
					return quest.questGiverID;
				}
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

		public MessageValue value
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

		public string runtimeSenderID => QuestMachineTags.ReplaceTags(StringField.GetStringValue(senderID), quest);

		public string runtimeTargetID => QuestMachineTags.ReplaceTags(StringField.GetStringValue(targetID), quest);

		public string runtimeMessage => QuestMachineTags.ReplaceTags(StringField.GetStringValue(message), quest);

		public string runtimeParameter => QuestMachineTags.ReplaceTags(StringField.GetStringValue(parameter), quest);

		public string runtimeStringValue => QuestMachineTags.ReplaceTags(value.stringValue, quest);

		public override string GetEditorName()
		{
			if (!StringField.IsNullOrEmpty(m_message))
			{
				return "Message: " + m_message.value + " " + StringField.GetStringValue(m_parameter) + " " + m_value.EditorNameValue();
			}
			return "Message";
		}

		public override void Execute()
		{
			if (value == null)
			{
				value = new MessageValue();
			}
			switch (value.valueType)
			{
			case MessageValueType.Int:
				MessageSystem.SendMessageWithTarget(runtimeSenderID, runtimeTargetID, runtimeMessage, runtimeParameter, value.intValue);
				break;
			case MessageValueType.String:
				MessageSystem.SendMessageWithTarget(runtimeSenderID, runtimeTargetID, runtimeMessage, runtimeParameter, runtimeStringValue);
				break;
			default:
				MessageSystem.SendMessageWithTarget(runtimeSenderID, runtimeTargetID, runtimeMessage, runtimeParameter);
				break;
			}
		}

		public override void AddTagsToDictionary()
		{
			AddTagsToDictionary(senderID);
			AddTagsToDictionary(targetID);
			AddTagsToDictionary(message);
			AddTagsToDictionary(parameter);
			if (value != null && value.valueType == MessageValueType.String)
			{
				AddTagsToDictionary(value.stringValue);
			}
		}
	}
}
