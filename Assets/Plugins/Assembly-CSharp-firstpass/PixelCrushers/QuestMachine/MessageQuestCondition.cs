using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class MessageQuestCondition : QuestCondition, IMessageHandler
	{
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

		[Tooltip("Required message. Condition is true when this message is received with the parameter below.")]
		[SerializeField]
		private StringField m_message;

		[Tooltip("Required parameter for message. Condition is true when the message above is received with this parameter. (Leave blank to accept any parameter.)")]
		[SerializeField]
		private StringField m_parameter;

		[Tooltip("Additional value to expected with the message.")]
		[SerializeField]
		private MessageValue m_value;

		private Coroutine addListenerCoroutine;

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

		public string runtimeStringValue
		{
			get
			{
				if (value == null)
				{
					return string.Empty;
				}
				return QuestMachineTags.ReplaceTags(value.stringValue, quest);
			}
		}

		public override string GetEditorName()
		{
			if (!StringField.IsNullOrEmpty(message))
			{
				return "Message: " + message.value + " " + StringField.GetStringValue(parameter) + " " + value.EditorNameValue();
			}
			return "Message";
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

		public override void StartChecking(System.Action trueAction)
		{
			base.StartChecking(trueAction);
			if (addListenerCoroutine == null)
			{
				addListenerCoroutine = QuestMachineConfiguration.instance.StartCoroutine(AddListenerAtEndOfFrame());
			}
		}

		public override void StopChecking()
		{
			base.StopChecking();
			if (addListenerCoroutine != null)
			{
				if (QuestMachineConfiguration.instance != null)
				{
					QuestMachineConfiguration.instance.StopCoroutine(addListenerCoroutine);
				}
				addListenerCoroutine = null;
			}
			MessageSystem.RemoveListener(this);
		}

		private IEnumerator AddListenerAtEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			MessageSystem.AddListener(this, runtimeMessage, runtimeParameter);
		}

		void IMessageHandler.OnMessage(MessageArgs messageArgs)
		{
			if (QuestMachineMessages.IsRequiredID(messageArgs.sender, runtimeSenderID) && QuestMachineMessages.IsRequiredID(messageArgs.target, runtimeTargetID) && IsRequiredValue(messageArgs))
			{
				if (QuestMachine.debug)
				{
					Debug.Log("Quest Machine: MessageQuestCondition.OnMessage( " + messageArgs.message + ", " + messageArgs.parameter + ")", quest);
				}
				SetTrue();
			}
		}

		private bool IsRequiredValue(MessageArgs messageArgs)
		{
			if (value == null)
			{
				return true;
			}
			if (value.valueType == MessageValueType.None)
			{
				return true;
			}
			if (messageArgs.firstValue == null)
			{
				return false;
			}
			switch (value.valueType)
			{
			case MessageValueType.String:
				return QuestMachineMessages.ArgToString(messageArgs.firstValue) == runtimeStringValue;
			case MessageValueType.Int:
				return QuestMachineMessages.ArgToInt(messageArgs.firstValue) == value.intValue;
			default:
				Debug.LogError("Quest Machine: Unhandled MessageValueType " + value.valueType.ToString() + ". Please contact the developer.", quest);
				return false;
			}
		}
	}
}
