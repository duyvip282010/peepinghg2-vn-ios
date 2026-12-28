using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class QuestBuilder
	{
		public Quest quest { get; set; }

		public QuestBuilder(StringField name)
		{
			CreateQuest(StringField.GetStringValue(name), name, name);
		}

		public QuestBuilder(string name)
		{
			CreateQuest(name, name, name);
		}

		public QuestBuilder(string name, StringField id, StringField title)
		{
			CreateQuest(name, id, title);
		}

		public QuestBuilder(string name, string id, string title)
		{
			CreateQuest(name, new StringField(id), new StringField(title));
		}

		public QuestBuilder(Quest quest)
		{
			this.quest = quest;
		}

		private void CreateQuest(string name, StringField id, StringField title)
		{
			quest = ScriptableObject.CreateInstance<Quest>();
			quest.Initialize();
			quest.isAsset = false;
			quest.isInstance = true;
			quest.name = name;
			quest.id = id;
			quest.title = title;
			GetStartNode().id = new StringField(id?.ToString() + ".start");
		}

		private void CreateQuest(string name, string id, string title)
		{
			CreateQuest(name, new StringField(id), new StringField(title));
		}

		public Quest ToQuest()
		{
			if (quest == null)
			{
				return null;
			}
			ValidateListSizes();
			quest.SetRuntimeReferences();
			return quest;
		}

		private void ValidateListSizes()
		{
			int num = Enum.GetNames(typeof(QuestState)).Length;
			QuestStateInfo.ValidateStateInfoListCount(quest.stateInfoList, num);
			for (int i = 0; i < num; i++)
			{
				QuestStateInfo.ValidateCategorizedContentListCount(quest.stateInfoList[i].categorizedContentList);
			}
		}

		public QuestCounter AddCounter(StringField counterName, int initialValue, int minValue, int maxValue, bool randomizeInitialValue, QuestCounterUpdateMode updateMode)
		{
			if (quest.counterList.Find((QuestCounter x) => object.Equals(x.name, counterName)) != null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Counter '" + counterName?.ToString() + "' already exists in QuestBuilder.");
				}
				return null;
			}
			QuestCounter questCounter = new QuestCounter(counterName, initialValue, minValue, maxValue, updateMode);
			quest.counterList.Add(questCounter);
			return questCounter;
		}

		public QuestCounter AddCounter(string counterName, int initialValue, int minValue, int maxValue, bool randomizeInitialValue, QuestCounterUpdateMode updateMode)
		{
			return AddCounter(new StringField(counterName), initialValue, minValue, maxValue, randomizeInitialValue, updateMode);
		}

		public void AddCounterMessageEvent(StringField counterName, StringField targetID, StringField message, StringField parameter, QuestCounterMessageEvent.Operation operation, int literalValue = 0)
		{
			QuestCounter counter = quest.GetCounter(counterName);
			if (counter == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: Counter '" + counterName?.ToString() + "' isn't present in QuestBuilder.");
				}
			}
			else
			{
				counter.updateMode = QuestCounterUpdateMode.Messages;
				counter.messageEventList.Add(new QuestCounterMessageEvent(targetID, message, parameter, operation, literalValue));
			}
		}

		public void AddCounterMessageEvent(StringField counterName, string targetID, string message, string parameter, QuestCounterMessageEvent.Operation operation, int literalValue = 0)
		{
			AddCounterMessageEvent(counterName, new StringField(targetID), new StringField(message), new StringField(parameter), operation, literalValue);
		}

		public void AddCounterMessageEvent(string counterName, string targetID, string message, string parameter, QuestCounterMessageEvent.Operation operation, int literalValue = 0)
		{
			AddCounterMessageEvent(new StringField(counterName), new StringField(targetID), new StringField(message), new StringField(parameter), operation, literalValue);
		}

		public void AssignRewards(RewardSystem[] rewardSystems, int points)
		{
			if (rewardSystems == null)
			{
				return;
			}
			int num = points;
			foreach (RewardSystem rewardSystem in rewardSystems)
			{
				if (!(rewardSystem == null))
				{
					num = rewardSystem.DetermineReward(num, quest);
					if (num <= 0)
					{
						break;
					}
				}
			}
		}

		public void AddOfferContents(params QuestContent[] contents)
		{
			AddContents(quest.offerContentList, contents);
		}

		public void AddOfferUnmetContents(params QuestContent[] contents)
		{
			AddContents(quest.offerConditionsUnmetContentList, contents);
		}

		public void AddContents(QuestContentSet contentSet, params QuestContent[] contents)
		{
			if (contentSet != null)
			{
				AddContents(contentSet.contentList, contents);
			}
		}

		public void AddContents(List<QuestContent> contentList, params QuestContent[] contents)
		{
			if (contentList != null && contents != null)
			{
				contentList.AddRange(contents);
			}
		}

		public QuestContent CreateTitleContent()
		{
			HeadingTextQuestContent headingTextQuestContent = ScriptableObject.CreateInstance<HeadingTextQuestContent>();
			headingTextQuestContent.name = "title";
			headingTextQuestContent.useQuestTitle = true;
			headingTextQuestContent.headingLevel = 1;
			return headingTextQuestContent;
		}

		public QuestContent CreateHeadingContent(StringField text, int level)
		{
			HeadingTextQuestContent headingTextQuestContent = ScriptableObject.CreateInstance<HeadingTextQuestContent>();
			headingTextQuestContent.name = "heading";
			headingTextQuestContent.useQuestTitle = false;
			headingTextQuestContent.headingText = text;
			headingTextQuestContent.headingLevel = level;
			return headingTextQuestContent;
		}

		public QuestContent CreateHeadingContent(string text, int level)
		{
			return CreateHeadingContent(new StringField(text), level);
		}

		public QuestContent CreateBodyContent(StringField text)
		{
			BodyTextQuestContent bodyTextQuestContent = ScriptableObject.CreateInstance<BodyTextQuestContent>();
			bodyTextQuestContent.name = "text";
			bodyTextQuestContent.bodyText = new StringField(text);
			return bodyTextQuestContent;
		}

		public QuestContent CreateBodyContent(string text)
		{
			return CreateBodyContent(new StringField(text));
		}

		public QuestNode GetStartNode()
		{
			return quest.nodeList[0];
		}

		public QuestNode AddNode(QuestNode parent, StringField id, StringField internalName, QuestNodeType nodeType, bool isOptional = false)
		{
			if (parent == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: QuestBuilder.AddNode must be provided a valid parent node.");
				}
				return null;
			}
			if (parent.childIndexList == null)
			{
				return null;
			}
			parent.childIndexList.Add(quest.nodeList.Count);
			QuestNode questNode = new QuestNode(id, internalName, nodeType, isOptional);
			questNode.canvasRect = new Rect(parent.canvasRect.x, parent.canvasRect.y + 20f + 48f, 120f, 48f);
			quest.nodeList.Add(questNode);
			QuestStateInfo.ValidateStateInfoListCount(questNode.stateInfoList);
			QuestStateInfo.ValidateCategorizedContentListCount(questNode.stateInfoList[1].categorizedContentList);
			QuestStateInfo.ValidateCategorizedContentListCount(questNode.stateInfoList[0].categorizedContentList);
			QuestStateInfo.ValidateCategorizedContentListCount(questNode.stateInfoList[2].categorizedContentList);
			return questNode;
		}

		public QuestNode AddNode(QuestNode parent, string id, string internalName, QuestNodeType nodeType, bool isOptional = false)
		{
			return AddNode(parent, new StringField(id), new StringField(internalName), nodeType, isOptional);
		}

		public QuestNode AddSuccessNode(QuestNode parent)
		{
			return AddNode(parent, "success", "Success", QuestNodeType.Success);
		}

		public QuestNode AddFailureNode(QuestNode parent)
		{
			return AddNode(parent, "failure", "Failure", QuestNodeType.Failure);
		}

		public QuestNode AddPassthroughNode(QuestNode parent, StringField id, StringField internalName)
		{
			return AddNode(parent, id, internalName, QuestNodeType.Passthrough);
		}

		public QuestNode AddPassthroughNode(QuestNode parent, string id, string internalName)
		{
			return AddPassthroughNode(parent, new StringField(id), new StringField(internalName));
		}

		public QuestNode AddConditionNode(QuestNode parent, StringField id, StringField internalName, ConditionCountMode conditionCountMode = ConditionCountMode.All, bool isOptional = false)
		{
			QuestNode questNode = AddNode(parent, id, internalName, QuestNodeType.Condition, isOptional);
			if (questNode == null)
			{
				return null;
			}
			questNode.conditionSet.conditionCountMode = conditionCountMode;
			return questNode;
		}

		public QuestNode AddConditionNode(QuestNode parent, string id, string internalName, ConditionCountMode conditionCountMode = ConditionCountMode.All, bool isOptional = false)
		{
			return AddConditionNode(parent, new StringField(id), new StringField(internalName), conditionCountMode, isOptional);
		}

		public QuestNode AddDiscussQuestNode(QuestNode parent, QuestMessageParticipant targetSpecifier, StringField targetID, bool isOptional = false)
		{
			QuestNode questNode = AddConditionNode(parent, "talkTo" + targetID, "Talk to " + targetID, ConditionCountMode.All, isOptional);
			AddMessageCondition(questNode, QuestMessageParticipant.Quester, new StringField(), targetSpecifier, targetID, new StringField("Discussed Quest"), quest.id);
			return questNode;
		}

		public CounterQuestCondition AddCounterCondition(QuestNode node, StringField counterName, CounterValueConditionMode conditionMode, QuestNumber requiredValue)
		{
			CounterQuestCondition counterQuestCondition = ScriptableObject.CreateInstance<CounterQuestCondition>();
			counterQuestCondition.name = "counterCondition";
			counterQuestCondition.counterIndex = quest.GetCounterIndex(counterName);
			counterQuestCondition.counterValueMode = conditionMode;
			counterQuestCondition.requiredCounterValue = requiredValue;
			node.conditionSet.conditionList.Add(counterQuestCondition);
			return counterQuestCondition;
		}

		public CounterQuestCondition AddCounterCondition(QuestNode node, StringField counterName, CounterValueConditionMode conditionMode, int requiredValue)
		{
			return AddCounterCondition(node, counterName, conditionMode, new QuestNumber(requiredValue));
		}

		public CounterQuestCondition AddCounterCondition(QuestNode node, string counterName, CounterValueConditionMode conditionMode, QuestNumber requiredValue)
		{
			return AddCounterCondition(node, new StringField(counterName), conditionMode, requiredValue);
		}

		public CounterQuestCondition AddCounterCondition(QuestNode node, string counterName, CounterValueConditionMode conditionMode, int requiredValue)
		{
			return AddCounterCondition(node, new StringField(counterName), conditionMode, new QuestNumber(requiredValue));
		}

		public MessageQuestCondition AddMessageCondition(QuestNode node, QuestMessageParticipant senderSpecifier, StringField senderID, QuestMessageParticipant targetSpecifier, StringField targetID, StringField message, StringField parameter, MessageValue value = null)
		{
			MessageQuestCondition messageQuestCondition = ScriptableObject.CreateInstance<MessageQuestCondition>();
			messageQuestCondition.name = "messageCondition";
			messageQuestCondition.senderSpecifier = senderSpecifier;
			messageQuestCondition.senderID = senderID;
			messageQuestCondition.targetSpecifier = targetSpecifier;
			messageQuestCondition.targetID = targetID;
			messageQuestCondition.message = message;
			messageQuestCondition.parameter = parameter;
			messageQuestCondition.value = ((value != null) ? value : new MessageValue());
			node.conditionSet.conditionList.Add(messageQuestCondition);
			return messageQuestCondition;
		}

		public MessageQuestCondition AddMessageCondition(QuestNode node, QuestMessageParticipant senderSpecifier, string senderID, QuestMessageParticipant targetSpecifier, string targetID, string message, string parameter, MessageValue value = null)
		{
			return AddMessageCondition(node, senderSpecifier, new StringField(targetID), targetSpecifier, new StringField(targetID), new StringField(message), new StringField(parameter), value);
		}

		public ParentQuestCondition AddParentCondition(QuestNode node, ConditionCountMode parentCountMode, int minParentCount = 1)
		{
			ParentQuestCondition parentQuestCondition = ScriptableObject.CreateInstance<ParentQuestCondition>();
			parentQuestCondition.name = "parentCondition";
			parentQuestCondition.parentCountMode = parentCountMode;
			parentQuestCondition.minParentCount = minParentCount;
			node.conditionSet.conditionList.Add(parentQuestCondition);
			return parentQuestCondition;
		}

		public QuestAction CreateAlertAction(StringField text)
		{
			return CreateAlertAction(StringField.GetStringValue(text));
		}

		public QuestAction CreateAlertAction(string text)
		{
			AlertQuestAction alertQuestAction = ScriptableObject.CreateInstance<AlertQuestAction>();
			AddContents(alertQuestAction.contentList, CreateBodyContent(text));
			return alertQuestAction;
		}

		public QuestAction CreateMessageAction(StringField message, StringField parameter)
		{
			return CreateMessageAction(StringField.GetStringValue(message), StringField.GetStringValue(parameter));
		}

		public QuestAction CreateMessageAction(string message, string parameter)
		{
			MessageQuestAction messageQuestAction = ScriptableObject.CreateInstance<MessageQuestAction>();
			messageQuestAction.message = new StringField(message);
			messageQuestAction.parameter = new StringField(parameter);
			return messageQuestAction;
		}

		public QuestAction CreateMessageAction(StringField text)
		{
			return CreateMessageAction(StringField.GetStringValue(text));
		}

		public QuestAction CreateMessageAction(string text)
		{
			if (text.Contains(":"))
			{
				int num = text.IndexOf(':');
				return CreateMessageAction(text.Substring(num + 1), text.Substring(0, num));
			}
			return CreateMessageAction(text, string.Empty);
		}

		public QuestAction CreateSetIndicatorAction(StringField questID, StringField entityID, QuestIndicatorState indicatorState)
		{
			SetIndicatorQuestAction setIndicatorQuestAction = ScriptableObject.CreateInstance<SetIndicatorQuestAction>();
			setIndicatorQuestAction.questID = questID;
			setIndicatorQuestAction.entityID = entityID;
			setIndicatorQuestAction.questIndicatorState = indicatorState;
			return setIndicatorQuestAction;
		}
	}
}
