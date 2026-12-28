using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestCounterMessageEventProxy
	{
		public QuestMessageParticipant sndSpec;

		public string snd;

		public QuestMessageParticipant tgtSpec;

		public string tgt;

		public string msg;

		public string parm;

		public QuestCounterMessageEvent.Operation op;

		public int val;

		public QuestCounterMessageEventProxy()
		{
		}

		public QuestCounterMessageEventProxy(QuestCounterMessageEvent messageEvent)
		{
			CopyFrom(messageEvent);
		}

		public void CopyFrom(QuestCounterMessageEvent messageEvent)
		{
			if (messageEvent == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterMessageEventProxy.CopyFrom source is null.");
				return;
			}
			sndSpec = messageEvent.senderSpecifier;
			snd = StringField.GetStringValue(messageEvent.senderID);
			tgtSpec = messageEvent.targetSpecifier;
			tgt = StringField.GetStringValue(messageEvent.targetID);
			msg = StringField.GetStringValue(messageEvent.message);
			parm = StringField.GetStringValue(messageEvent.parameter);
			op = messageEvent.operation;
			val = messageEvent.literalValue;
		}

		public void CopyTo(QuestCounterMessageEvent messageEvent)
		{
			if (messageEvent == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterMessageEventProxy.CopyTo destination is null.");
				return;
			}
			messageEvent.senderSpecifier = sndSpec;
			messageEvent.senderID = new StringField(snd);
			messageEvent.targetSpecifier = tgtSpec;
			messageEvent.targetID = new StringField(tgt);
			messageEvent.message = new StringField(msg);
			messageEvent.parameter = new StringField(parm);
			messageEvent.operation = op;
			messageEvent.literalValue = val;
		}

		public static QuestCounterMessageEventProxy[] NewArray(List<QuestCounterMessageEvent> messageEvents)
		{
			if (messageEvents == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterMessageEventProxy.NewArray source is null.");
				return new QuestCounterMessageEventProxy[0];
			}
			QuestCounterMessageEventProxy[] array = new QuestCounterMessageEventProxy[messageEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestCounterMessageEventProxy(messageEvents[i]);
			}
			return array;
		}

		public static List<QuestCounterMessageEvent> CreateList(QuestCounterMessageEventProxy[] messageEventsProxy)
		{
			List<QuestCounterMessageEvent> list = new List<QuestCounterMessageEvent>();
			if (messageEventsProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestCounterMessageEventProxy.CreateList source is null.");
				return list;
			}
			for (int i = 0; i < messageEventsProxy.Length; i++)
			{
				QuestCounterMessageEvent questCounterMessageEvent = new QuestCounterMessageEvent();
				messageEventsProxy[i].CopyTo(questCounterMessageEvent);
				list.Add(questCounterMessageEvent);
			}
			return list;
		}
	}
}
