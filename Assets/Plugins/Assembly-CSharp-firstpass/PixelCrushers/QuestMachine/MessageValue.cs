using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class MessageValue
	{
		[Tooltip("Type of optional value to pass with message.")]
		[SerializeField]
		private MessageValueType m_valueType;

		[Tooltip("Optional int value to pass with message.")]
		[SerializeField]
		private int m_intValue;

		[Tooltip("Optional string value to pass with message.")]
		[SerializeField]
		private string m_stringValue;

		public MessageValueType valueType
		{
			get
			{
				return m_valueType;
			}
			set
			{
				m_valueType = value;
				if (value != MessageValueType.String)
				{
					m_stringValue = null;
				}
			}
		}

		public int intValue
		{
			get
			{
				return m_intValue;
			}
			set
			{
				valueType = MessageValueType.Int;
				m_intValue = value;
				m_stringValue = null;
			}
		}

		public string stringValue
		{
			get
			{
				return m_stringValue;
			}
			set
			{
				valueType = MessageValueType.String;
				m_stringValue = value;
			}
		}

		public MessageValue()
		{
		}

		public MessageValue(int i)
		{
			m_valueType = MessageValueType.Int;
			m_intValue = i;
		}

		public MessageValue(string s)
		{
			m_valueType = MessageValueType.String;
			m_stringValue = s;
		}

		public MessageValue(StringField sf)
		{
			m_valueType = MessageValueType.String;
			m_stringValue = StringField.GetStringValue(sf);
		}

		public override string ToString()
		{
			return valueType switch
			{
				MessageValueType.Int => intValue.ToString(), 
				MessageValueType.String => stringValue, 
				_ => "MessageValue", 
			};
		}

		public string EditorNameValue()
		{
			return valueType switch
			{
				MessageValueType.Int => intValue.ToString(), 
				MessageValueType.String => stringValue, 
				_ => string.Empty, 
			};
		}
	}
}
