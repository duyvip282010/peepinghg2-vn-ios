using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestProxy
	{
		public static bool includeCanvasRect;

		public bool isInstance;

		public string id;

		public string displayName;

		public string iconPath;

		public string group;

		public string[] labels;

		public string giver;

		public bool isTrackable;

		public bool track;

		public bool isAbandonable;

		public bool rememberIfAbandoned;

		public QuestConditionSetProxy autostartConditionSet;

		public QuestConditionSetProxy offerConditionSet;

		public QuestContentProxy[] offerUnmetContentList;

		public QuestContentProxy[] offerContentList;

		public bool infinitelyRepeatable;

		public int maxTimes;

		public int timesAccepted;

		public float cooldownSecs;

		public float cooldownSecsRemain;

		public QuestState state;

		public QuestStateInfoProxy[] stateInfoList;

		public QuestCounterProxy[] counterList;

		public QuestNodeProxy[] nodeList;

		public TagDictionary tags;

		public QuestIndicatorStateRecordProxy[] indicators;

		public string goalEntity;

		public QuestProxy()
		{
		}

		public QuestProxy(Quest quest)
		{
			CopyFrom(quest);
		}

		public void CopyFrom(Quest quest)
		{
			if (quest == null)
			{
				Debug.LogWarning("Quest Machine: QuestProxy.CopyFrom source quest is null.");
				return;
			}
			isInstance = quest.isInstance;
			id = StringField.GetStringValue(quest.id);
			displayName = StringField.GetStringValue(quest.title);
			iconPath = QuestMachine.GetImagePath(quest.icon);
			group = StringField.GetStringValue(quest.group);
			labels = StringFieldsToStrings(quest.labels);
			giver = StringField.GetStringValue(quest.questGiverID);
			isTrackable = quest.isTrackable;
			track = quest.showInTrackHUD;
			isAbandonable = quest.isAbandonable;
			rememberIfAbandoned = quest.rememberIfAbandoned;
			autostartConditionSet = new QuestConditionSetProxy(quest.autostartConditionSet);
			offerConditionSet = new QuestConditionSetProxy(quest.offerConditionSet);
			offerUnmetContentList = QuestContentProxy.NewArray(quest.offerConditionsUnmetContentList);
			offerContentList = QuestContentProxy.NewArray(quest.offerContentList);
			infinitelyRepeatable = quest.infinitelyRepeatable;
			maxTimes = quest.maxTimes;
			timesAccepted = quest.timesAccepted;
			cooldownSecs = quest.cooldownSeconds;
			cooldownSecsRemain = quest.cooldownSecondsRemaining;
			state = quest.GetState();
			stateInfoList = QuestStateInfoProxy.NewArray(quest.stateInfoList);
			counterList = QuestCounterProxy.NewArray(quest.counterList);
			nodeList = QuestNodeProxy.NewArray(quest.nodeList);
			tags = new TagDictionary(quest.tagDictionary);
			indicators = QuestIndicatorStateRecordProxy.NewArray(quest.indicatorStates);
			goalEntity = quest.goalEntityTypeName;
		}

		public void CopyTo(Quest quest)
		{
			if (quest == null)
			{
				Debug.LogWarning("Quest Machine: QuestProxy.CopyTo destination quest is null.");
				return;
			}
			quest.isInstance = isInstance;
			quest.id = new StringField(id);
			quest.title = new StringField(displayName);
			quest.group = new StringField(group);
			quest.labels = StringsToStringFields(labels);
			quest.icon = QuestMachine.GetImage(iconPath);
			quest.questGiverID = new StringField(giver);
			quest.isTrackable = isTrackable;
			quest.showInTrackHUD = track;
			quest.isAbandonable = isAbandonable;
			quest.rememberIfAbandoned = rememberIfAbandoned;
			quest.autostartConditionSet = autostartConditionSet.CreateConditionSet();
			quest.offerConditionSet = offerConditionSet.CreateConditionSet();
			quest.offerConditionsUnmetContentList = QuestContentProxy.CreateList(offerUnmetContentList);
			quest.offerContentList = QuestContentProxy.CreateList(offerContentList);
			quest.infinitelyRepeatable = infinitelyRepeatable;
			quest.maxTimes = maxTimes;
			quest.timesAccepted = timesAccepted;
			quest.UpdateCooldown();
			quest.cooldownSeconds = cooldownSecs;
			quest.cooldownSecondsRemaining = cooldownSecsRemain;
			quest.stateInfoList = QuestStateInfoProxy.CreateList(stateInfoList);
			quest.counterList = QuestCounterProxy.CreateList(counterList);
			quest.nodeList = QuestNodeProxy.CreateList(nodeList);
			quest.tagDictionary = new TagDictionary(tags);
			quest.indicatorStates = QuestIndicatorStateRecordProxy.ArrayToDictionary(indicators);
			quest.goalEntityTypeName = goalEntity;
			quest.SetRuntimeReferences();
			quest.SetState(state, informListeners: false);
			QuestNodeProxy.CopyStatesTo(nodeList, quest);
		}

		private string[] StringFieldsToStrings(List<StringField> stringFields)
		{
			if (stringFields == null)
			{
				return new string[0];
			}
			string[] array = new string[stringFields.Count];
			for (int i = 0; i < stringFields.Count; i++)
			{
				array[i] = StringField.GetStringValue(stringFields[i]);
			}
			return array;
		}

		private List<StringField> StringsToStringFields(string[] strings)
		{
			List<StringField> list = new List<StringField>();
			if (strings == null)
			{
				return list;
			}
			for (int i = 0; i < strings.Length; i++)
			{
				list.Add(new StringField(strings[i]));
			}
			return list;
		}
	}
}
