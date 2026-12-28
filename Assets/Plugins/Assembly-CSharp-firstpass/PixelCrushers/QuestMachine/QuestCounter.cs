using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestCounter : IMessageHandler
	{
		[Tooltip("Quest counter name.")]
		[SerializeField]
		private StringField m_name;

		[Tooltip("Current value. This value is always clamped between Min Value and Max Value. Make sure Min and Max Values are set appropriately.")]
		[SerializeField]
		private int m_currentValue;

		[Tooltip("Set the initial value to a random value between Min Value and Max Value.")]
		[SerializeField]
		private bool m_randomizeInitialValue;

		[Tooltip("Min value.")]
		[SerializeField]
		private int m_minValue;

		[Tooltip("Max value.")]
		[SerializeField]
		private int m_maxValue = 100;

		[Tooltip("How this counter updates it value.")]
		[SerializeField]
		private QuestCounterUpdateMode m_updateMode;

		[Tooltip("When Update Mode is Messages, these messages affect the counter value.")]
		[SerializeField]
		private List<QuestCounterMessageEvent> m_messageEventList = new List<QuestCounterMessageEvent>();

		private bool m_isListening;

		private Quest m_quest;

		public StringField name
		{
			get
			{
				return m_name;
			}
			set
			{
				m_name = value;
			}
		}

		public int currentValue
		{
			get
			{
				return m_currentValue;
			}
			set
			{
				SetValue(value);
			}
		}

		public bool randomizeInitialValue
		{
			get
			{
				return m_randomizeInitialValue;
			}
			set
			{
				m_randomizeInitialValue = value;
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

		private StringField questID
		{
			get
			{
				if (!(m_quest != null))
				{
					return StringField.empty;
				}
				return m_quest.id;
			}
		}

		public event QuestCounterParameterDelegate changed = delegate
		{
		};

		public QuestCounter()
		{
		}

		public QuestCounter(StringField name, int currentValue, int minValue, int maxValue, QuestCounterUpdateMode updateMode)
		{
			m_name = name;
			m_currentValue = currentValue;
			m_minValue = minValue;
			m_maxValue = maxValue;
			m_updateMode = QuestCounterUpdateMode.Messages;
		}

		public void SetRuntimeReferences(Quest quest)
		{
			m_quest = quest;
		}

		public void InitializeToRandomValue()
		{
			if (randomizeInitialValue)
			{
				m_currentValue = UnityEngine.Random.Range(minValue, maxValue + 1);
			}
		}

		public void SetValue(int newValue, QuestCounterSetValueMode setValueMode = QuestCounterSetValueMode.InformListeners)
		{
			int num = Mathf.Clamp(newValue, minValue, maxValue);
			if (num == m_currentValue)
			{
				return;
			}
			m_currentValue = num;
			if (setValueMode == QuestCounterSetValueMode.DontInformListeners)
			{
				return;
			}
			if (updateMode == QuestCounterUpdateMode.DataSync && setValueMode != QuestCounterSetValueMode.DontInformDataSync)
			{
				MessageSystem.SendMessage(this, "Request Data Source Change Value", name, currentValue);
			}
			QuestMachineMessages.QuestCounterChanged(this, questID, name, currentValue);
			if (QuestMachine.allowExceptions)
			{
				changed(this);
				return;
			}
			try
			{
				changed(this);
			}
			catch (Exception exception)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogException(exception);
				}
			}
		}

		public void SetListeners(bool enable)
		{
			if (!Application.isPlaying || (enable && m_isListening) || (!enable && !m_isListening))
			{
				return;
			}
			m_isListening = enable;
			if (enable)
			{
				switch (updateMode)
				{
				case QuestCounterUpdateMode.DataSync:
					MessageSystem.AddListener(this, "Data Source Value Changed", name);
					break;
				case QuestCounterUpdateMode.Messages:
					MessageSystem.AddListener(this, "Set Quest Counter", name);
					MessageSystem.AddListener(this, "Increment Quest Counter", name);
					break;
				default:
					if (Debug.isDebugBuild)
					{
						Debug.LogWarning("Quest Machine: Internal error. Unrecognized counter update mode '" + updateMode.ToString() + "'. Please contact the developer.", m_quest);
					}
					break;
				}
				if (messageEventList == null)
				{
					return;
				}
				for (int i = 0; i < messageEventList.Count; i++)
				{
					QuestCounterMessageEvent questCounterMessageEvent = messageEventList[i];
					if (questCounterMessageEvent != null)
					{
						MessageSystem.AddListener(this, QuestMachineTags.ReplaceTags(questCounterMessageEvent.message, m_quest), QuestMachineTags.ReplaceTags(questCounterMessageEvent.parameter, m_quest));
					}
				}
			}
			else
			{
				MessageSystem.RemoveListener(this);
			}
		}

		public void OnMessage(MessageArgs messageArgs)
		{
			if (QuestMachine.debug)
			{
				Debug.Log("Quest Machine: QuestCounter[" + name?.ToString() + "].OnMessage(" + messageArgs.message + ", " + messageArgs.parameter + ")", m_quest);
			}
			int num = m_currentValue;
			switch (messageArgs.message)
			{
			case "Data Source Value Changed":
				num = messageArgs.intValue;
				break;
			case "Set Quest Counter":
				num = messageArgs.intValue;
				break;
			case "Increment Quest Counter":
				num += messageArgs.intValue;
				break;
			default:
			{
				if (messageEventList == null)
				{
					break;
				}
				for (int i = 0; i < messageEventList.Count; i++)
				{
					QuestCounterMessageEvent questCounterMessageEvent = messageEventList[i];
					if (questCounterMessageEvent != null && messageArgs.Matches(questCounterMessageEvent.message, questCounterMessageEvent.parameter) && QuestMachineMessages.IsRequiredID(messageArgs.sender, QuestMachineTags.ReplaceTags(questCounterMessageEvent.senderID, m_quest)) && QuestMachineMessages.IsRequiredID(messageArgs.target, QuestMachineTags.ReplaceTags(questCounterMessageEvent.targetID, m_quest)))
					{
						switch (questCounterMessageEvent.operation)
						{
						case QuestCounterMessageEvent.Operation.ModifyByLiteralValue:
							num += questCounterMessageEvent.literalValue;
							break;
						case QuestCounterMessageEvent.Operation.ModifyByMessageValue:
							num += messageArgs.intValue;
							break;
						case QuestCounterMessageEvent.Operation.SetToLiteralValue:
							num = questCounterMessageEvent.literalValue;
							break;
						case QuestCounterMessageEvent.Operation.SetToMessageValue:
							num = messageArgs.intValue;
							break;
						}
					}
				}
				break;
			}
			}
			SetValue(num, QuestCounterSetValueMode.DontInformDataSync);
		}
	}
}
