using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestConditionProxy
	{
		public string t;

		public string s;

		public const string CounterTypeString = "Counter";

		public const string MessageTypeString = "Message";

		public const string TimerTypeString = "Timer";

		public QuestConditionProxy()
		{
		}

		public QuestConditionProxy(QuestCondition questCondition)
		{
			CopyFrom(questCondition);
		}

		public void CopyFrom(QuestCondition questCondition)
		{
			if (questCondition == null)
			{
				Debug.LogWarning("Quest Machine: QuestConditionProxy.CopyFrom source is null.");
				return;
			}
			t = questCondition.GetType().FullName;
			questCondition.OnBeforeProxySerialization();
			if (questCondition is CounterQuestCondition)
			{
				t = "Counter";
				s = GetCounterQuestConditionProxyData(questCondition as CounterQuestCondition);
			}
			else if (questCondition is MessageQuestCondition)
			{
				t = "Message";
				s = GetMessageQuestConditionProxyData(questCondition as MessageQuestCondition);
			}
			else if (questCondition is TimerQuestCondition)
			{
				t = "Timer";
				s = GetTimerQuestConditionProxyData(questCondition as TimerQuestCondition);
			}
			else
			{
				s = JsonUtility.ToJson(questCondition);
			}
		}

		public static QuestConditionProxy[] NewArray(List<QuestCondition> conditions)
		{
			if (conditions == null)
			{
				Debug.LogWarning("Quest Machine: QuestConditionProxy.NewArray source is null.");
				return new QuestConditionProxy[0];
			}
			QuestConditionProxy[] array = new QuestConditionProxy[conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestConditionProxy(conditions[i]);
			}
			return array;
		}

		public static List<QuestCondition> CreateList(QuestConditionProxy[] conditionsProxy)
		{
			List<QuestCondition> list = new List<QuestCondition>();
			if (conditionsProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestConditionProxy.CreateList source is null.");
				return list;
			}
			foreach (QuestConditionProxy questConditionProxy in conditionsProxy)
			{
				if (questConditionProxy == null || string.IsNullOrEmpty(questConditionProxy.t) || string.IsNullOrEmpty(questConditionProxy.s))
				{
					continue;
				}
				QuestCondition questCondition = null;
				if (string.Equals(questConditionProxy.t, "Counter"))
				{
					questCondition = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(CounterQuestCondition))) as CounterQuestCondition;
					ApplyCounterQuestConditionProxyData(questCondition as CounterQuestCondition, questConditionProxy.s);
				}
				else if (string.Equals(questConditionProxy.t, "Message"))
				{
					questCondition = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(MessageQuestCondition))) as MessageQuestCondition;
					ApplyMessageQuestConditionProxyData(questCondition as MessageQuestCondition, questConditionProxy.s);
				}
				else if (string.Equals(questConditionProxy.t, "Timer"))
				{
					questCondition = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(TimerQuestCondition))) as TimerQuestCondition;
					ApplyTimerQuestConditionProxyData(questCondition as TimerQuestCondition, questConditionProxy.s);
				}
				else
				{
					Type typeFromName = RuntimeTypeUtility.GetTypeFromName(questConditionProxy.t);
					questCondition = ScriptableObject.CreateInstance(RuntimeTypeUtility.GetWrapperType(typeFromName) ?? typeFromName) as QuestCondition;
					if (questCondition != null)
					{
						JsonUtility.FromJsonOverwrite(questConditionProxy.s, questCondition);
					}
				}
				if (questCondition != null)
				{
					questCondition.OnAfterProxyDeserialization();
					list.Add(questCondition);
				}
			}
			return list;
		}

		private static string GetCounterQuestConditionProxyData(CounterQuestCondition counterQuestCondition)
		{
			return (int)counterQuestCondition.counterValueMode + ";" + (int)counterQuestCondition.requiredCounterValue.valueType + ";" + counterQuestCondition.requiredCounterValue.literalValue + ";" + counterQuestCondition.requiredCounterValue.counterIndex + ";" + counterQuestCondition.counterIndex + ";" + (counterQuestCondition.alreadyTrue ? "1" : "0");
		}

		private static void ApplyCounterQuestConditionProxyData(CounterQuestCondition counterQuestCondition, string s)
		{
			if (counterQuestCondition == null || s == null)
			{
				return;
			}
			string[] array = s.Split(';');
			if (array.Length >= 5)
			{
				counterQuestCondition.counterValueMode = (CounterValueConditionMode)SafeConvert.ToInt(array[0]);
				QuestNumber.ValueType valueType = (QuestNumber.ValueType)SafeConvert.ToInt(array[1]);
				switch (valueType)
				{
				case QuestNumber.ValueType.Literal:
					counterQuestCondition.requiredCounterValue = new QuestNumber(SafeConvert.ToInt(array[2]));
					break;
				case QuestNumber.ValueType.CounterValue:
				case QuestNumber.ValueType.CounterMinValue:
				case QuestNumber.ValueType.CounterMaxValue:
					counterQuestCondition.requiredCounterValue = new QuestNumber();
					counterQuestCondition.requiredCounterValue.valueType = valueType;
					counterQuestCondition.requiredCounterValue.counterIndex = SafeConvert.ToInt(array[3]);
					break;
				default:
					counterQuestCondition.requiredCounterValue = new QuestNumber();
					break;
				}
				counterQuestCondition.counterIndex = SafeConvert.ToInt(array[4]);
				counterQuestCondition.alreadyTrue = array.Length > 5 && array[5] == "1";
			}
		}

		private static string GetMessageQuestConditionProxyData(MessageQuestCondition messageQuestCondition)
		{
			MessageValueType messageValueType = ((messageQuestCondition.value != null) ? messageQuestCondition.value.valueType : MessageValueType.None);
			string[] array = new string[15]
			{
				((int)messageQuestCondition.senderSpecifier).ToString(),
				";",
				messageQuestCondition.senderID?.ToString(),
				";",
				((int)messageQuestCondition.targetSpecifier).ToString(),
				";",
				messageQuestCondition.targetID?.ToString(),
				";",
				messageQuestCondition.message?.ToString(),
				";",
				messageQuestCondition.parameter?.ToString(),
				";",
				null,
				null,
				null
			};
			int num = (int)messageValueType;
			array[12] = num.ToString();
			array[13] = ";";
			array[14] = (messageQuestCondition.alreadyTrue ? "1" : "0");
			string text = string.Concat(array);
			switch (messageValueType)
			{
			case MessageValueType.Int:
				text = text + ";" + messageQuestCondition.value.intValue;
				break;
			case MessageValueType.String:
				text = text + ";" + messageQuestCondition.value.stringValue;
				break;
			}
			return text;
		}

		private static void ApplyMessageQuestConditionProxyData(MessageQuestCondition messageQuestCondition, string s)
		{
			if (messageQuestCondition == null || s == null)
			{
				return;
			}
			string[] array = s.Split(';');
			if (array.Length >= 7)
			{
				messageQuestCondition.senderSpecifier = (QuestMessageParticipant)SafeConvert.ToInt(array[0]);
				messageQuestCondition.senderID = new StringField(array[1]);
				messageQuestCondition.targetSpecifier = (QuestMessageParticipant)SafeConvert.ToInt(array[2]);
				messageQuestCondition.targetID = new StringField(array[3]);
				messageQuestCondition.message = new StringField(array[4]);
				messageQuestCondition.parameter = new StringField(array[5]);
				switch ((MessageValueType)SafeConvert.ToInt(array[6]))
				{
				case MessageValueType.Int:
					messageQuestCondition.value = new MessageValue(SafeConvert.ToInt(array[7]));
					break;
				case MessageValueType.String:
					messageQuestCondition.value = new MessageValue(array[7]);
					break;
				default:
					messageQuestCondition.value = new MessageValue();
					break;
				}
				messageQuestCondition.alreadyTrue = array.Length > 7 && array[7] == "1";
			}
		}

		private static string GetTimerQuestConditionProxyData(TimerQuestCondition timerQuestCondition)
		{
			return timerQuestCondition.counterIndex + ";" + (timerQuestCondition.alreadyTrue ? "1" : "0");
		}

		private static void ApplyTimerQuestConditionProxyData(TimerQuestCondition timerQuestCondition, string s)
		{
			if (!(timerQuestCondition == null) && s != null)
			{
				string[] array = s.Split(';');
				if (array.Length >= 1)
				{
					timerQuestCondition.counterIndex = SafeConvert.ToInt(array[0]);
					timerQuestCondition.alreadyTrue = array.Length > 1 && array[1] == "1";
				}
			}
		}
	}
}
