using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class PlanToQuestBuilder
	{
		public virtual Quest ConvertPlanToQuest(QuestEntity entity, StringField group, PlanStep goal, Motive motive, Plan plan, bool requireReturnToComplete, List<QuestContent> rewardsUIContents, List<RewardSystem> rewardSystems)
		{
			string name = goal.fact.entityType.name;
			string descriptor = goal.fact.entityType.GetDescriptor(goal.requiredCounterValue);
			string stringValue = StringField.GetStringValue(goal.fact.domainType.displayName);
			BuildTitle(goal, descriptor, out var title, out var questID);
			QuestBuilder questBuilder = new QuestBuilder(title, questID, title);
			SetMainInfo(questBuilder, questID, title, group, goal);
			AddTagsToDictionary(questBuilder.quest.tagDictionary, goal);
			questBuilder.GetStartNode().canvasRect = new Rect(120f, 48f, 120f, 48f);
			AddOfferText(questBuilder, name, descriptor, stringValue, goal, motive);
			int count = questBuilder.quest.offerContentList.Count;
			AddRewards(questBuilder, entity, goal, rewardsUIContents, rewardSystems);
			AddQuestHeadings(questBuilder, goal);
			AddSuccessfulText(questBuilder, name, descriptor, stringValue, goal);
			QuestNode questNode = AddSteps(questBuilder, stringValue, goal, plan);
			if (requireReturnToComplete)
			{
				questNode = AddReturnNode(questBuilder, questNode, entity, name, descriptor, stringValue, goal, count);
			}
			questBuilder.AddSuccessNode(questNode);
			AddRewardsNode(questBuilder, count);
			return questBuilder.ToQuest();
		}

		protected virtual void BuildTitle(PlanStep goal, string mainTargetDescriptor, out string title, out string questID)
		{
			title = goal.action.displayName?.ToString() + " " + mainTargetDescriptor;
			questID = title + " " + Guid.NewGuid().ToString();
		}

		protected virtual void SetMainInfo(QuestBuilder questBuilder, string questID, string title, StringField group, PlanStep goal)
		{
			questBuilder.quest.isTrackable = true;
			questBuilder.quest.showInTrackHUD = true;
			questBuilder.quest.icon = goal.fact.entityType.image;
			questBuilder.quest.group = new StringField(group);
			questBuilder.quest.goalEntityTypeName = goal.fact.entityType.name;
		}

		protected virtual void AddOfferText(QuestBuilder questBuilder, string mainTargetEntity, string mainTargetDescriptor, string domainName, PlanStep goal, Motive motive)
		{
			string s;
			if (motive != null)
			{
				s = StringField.GetStringValue(motive.text);
			}
			else
			{
				s = ((goal.action.motives.Length != 0) ? StringField.GetStringValue(goal.action.motives[0].text) : StringField.GetStringValue(goal.action.actionText.activeText.dialogueText));
			}
			s = ReplaceStepTags(s, mainTargetEntity, mainTargetDescriptor, domainName, string.Empty, 0);
			questBuilder.AddOfferContents(questBuilder.CreateTitleContent(), questBuilder.CreateBodyContent(s));
		}

		protected virtual void AddRewards(QuestBuilder questBuilder, QuestEntity entity, PlanStep goal, List<QuestContent> rewardsUIContents, List<RewardSystem> rewardSystems)
		{
			if (QuestGenerator.detailedDebug)
			{
				Debug.Log("Quest Machine: [Generator] Checking " + rewardSystems.Count + " reward systems for " + goal.fact.count + " " + goal.fact.entityType.name + " (level " + goal.fact.entityType.level + ") on " + entity.name, entity);
			}
			questBuilder.AddOfferContents(QuestSubasset.CloneList(rewardsUIContents).ToArray());
			int num = goal.fact.entityType.level * goal.fact.count;
			for (int i = 0; i < rewardSystems.Count; i++)
			{
				RewardSystem rewardSystem = rewardSystems[i];
				if (!(rewardSystem == null) && !(UnityEngine.Random.value > rewardSystem.probability))
				{
					num = rewardSystem.DetermineReward(num, questBuilder.quest, goal.fact.entityType);
					if (num <= 0)
					{
						break;
					}
				}
			}
		}

		protected virtual void AddQuestHeadings(QuestBuilder questBuilder, PlanStep goal)
		{
			bool addToSuccessfulList = !StringField.IsNullOrEmpty(goal.action.actionText.completedText.dialogueText);
			bool addToSuccessfulList2 = !StringField.IsNullOrEmpty(goal.action.actionText.completedText.journalText);
			AddQuestHeading(questBuilder, QuestContentCategory.Dialogue, addToSuccessfulList);
			AddQuestHeading(questBuilder, QuestContentCategory.Journal, addToSuccessfulList2);
			AddQuestHeading(questBuilder, QuestContentCategory.HUD, addToSuccessfulList: false);
		}

		protected virtual void AddQuestHeading(QuestBuilder questBuilder, QuestContentCategory category, bool addToSuccessfulList)
		{
			questBuilder.AddContents(questBuilder.quest.stateInfoList[1].categorizedContentList[(int)category], questBuilder.CreateTitleContent());
			if (addToSuccessfulList && category != QuestContentCategory.HUD)
			{
				questBuilder.AddContents(questBuilder.quest.stateInfoList[2].categorizedContentList[(int)category], questBuilder.CreateTitleContent());
			}
		}

		protected virtual void AddSuccessfulText(QuestBuilder questBuilder, string mainTargetEntity, string mainTargetDescriptor, string domainName, PlanStep goal)
		{
			QuestStateInfo stateInfo = questBuilder.quest.GetStateInfo(QuestState.Successful);
			bool flag = !StringField.IsNullOrEmpty(goal.action.actionText.completedText.dialogueText);
			bool flag2 = !StringField.IsNullOrEmpty(goal.action.actionText.completedText.journalText);
			if (flag)
			{
				QuestContent questContent = questBuilder.CreateBodyContent(ReplaceStepTags(goal.action.actionText.completedText.dialogueText.value, mainTargetEntity, mainTargetDescriptor, domainName, string.Empty, 0));
				questBuilder.AddContents(stateInfo.GetContentList(QuestContentCategory.Dialogue), questContent);
			}
			if (flag2)
			{
				QuestContent questContent2 = questBuilder.CreateBodyContent(ReplaceStepTags(goal.action.actionText.completedText.journalText.value, mainTargetEntity, mainTargetDescriptor, domainName, string.Empty, 0));
				questBuilder.AddContents(stateInfo.GetContentList(QuestContentCategory.Journal), questContent2);
			}
		}

		protected virtual QuestNode AddSteps(QuestBuilder questBuilder, string domainName, PlanStep goal, Plan plan)
		{
			QuestNode questNode = questBuilder.GetStartNode();
			HashSet<string> counterNames = new HashSet<string>();
			for (int i = 0; i < plan.steps.Count; i++)
			{
				PlanStep planStep = plan.steps[i];
				bool isLastStepCompletion = i == plan.steps.Count - 1;
				string name = planStep.fact.entityType.name;
				string descriptor = planStep.fact.entityType.GetDescriptor(planStep.requiredCounterValue);
				string id = (i + 1).ToString();
				string internalName = planStep.action.displayName?.ToString() + " " + descriptor;
				QuestNode questNode2 = questBuilder.AddConditionNode(questNode, id, internalName);
				questNode = questNode2;
				string counterName = string.Empty;
				int requiredCounterValue = 0;
				AddStepCondition(questBuilder, questNode2, name, descriptor, domainName, counterNames, out counterName, out requiredCounterValue, goal, planStep);
				QuestStateInfo questStateInfo = questNode2.stateInfoList[1];
				AddStepNodeText(questBuilder, questNode2, questStateInfo, name, descriptor, domainName, counterName, requiredCounterValue, planStep, planStep.action.actionText.activeText, isLastStepCompletion: false);
				if (!StringField.IsNullOrEmpty(planStep.action.actionText.activeText.alertText))
				{
					QuestAction item = questBuilder.CreateAlertAction(ReplaceStepTags(planStep.action.actionText.activeText.alertText.value, name, descriptor, domainName, counterName, requiredCounterValue));
					questStateInfo.actionList.Add(item);
				}
				if (!StringField.IsNullOrEmpty(planStep.action.sendMessageOnActive))
				{
					QuestAction item2 = questBuilder.CreateMessageAction(ReplaceStepTags(planStep.action.sendMessageOnActive.value, name, descriptor, domainName, counterName, requiredCounterValue));
					questStateInfo.actionList.Add(item2);
				}
				QuestStateInfo questStateInfo2 = questNode2.stateInfoList[2];
				AddStepNodeText(questBuilder, questNode2, questStateInfo2, name, descriptor, domainName, counterName, requiredCounterValue, planStep, planStep.action.actionText.completedText, isLastStepCompletion);
				if (!StringField.IsNullOrEmpty(planStep.action.sendMessageOnCompletion))
				{
					QuestAction item3 = questBuilder.CreateMessageAction(ReplaceStepTags(planStep.action.sendMessageOnCompletion.value, name, descriptor, domainName, counterName, requiredCounterValue));
					questStateInfo2.actionList.Add(item3);
				}
			}
			return questNode;
		}

		protected virtual void AddStepCondition(QuestBuilder questBuilder, QuestNode conditionNode, string targetEntity, string targetDescriptor, string domainName, HashSet<string> counterNames, out string counterName, out int requiredCounterValue, PlanStep goal, PlanStep step)
		{
			counterName = string.Empty;
			requiredCounterValue = 0;
			ActionCompletion completion = step.action.completion;
			if (completion.mode == ActionCompletion.Mode.Counter)
			{
				counterName = goal.fact.entityType.pluralDisplayName.value + completion.baseCounterName.value;
				if (!counterNames.Contains(counterName))
				{
					QuestCounter questCounter = questBuilder.AddCounter(counterName, completion.initialValue, completion.minValue, completion.maxValue, randomizeInitialValue: false, completion.updateMode);
					foreach (QuestCounterMessageEvent messageEvent in completion.messageEventList)
					{
						string text = StringField.GetStringValue(messageEvent.parameter).Replace("{TARGETENTITY}", targetEntity).Replace("{DOMAIN}", domainName);
						QuestCounterMessageEvent questCounterMessageEvent = new QuestCounterMessageEvent(messageEvent.targetID, messageEvent.message, new StringField(text), messageEvent.operation, messageEvent.literalValue);
						questCounterMessageEvent.senderSpecifier = GetSpecifier(step.action.completion.senderSpecifier, step.action.completion.senderID);
						questCounterMessageEvent.targetSpecifier = GetSpecifier(step.action.completion.targetSpecifier, step.action.completion.targetID);
						questCounterMessageEvent.senderID = step.action.completion.senderID;
						questCounterMessageEvent.targetID = step.action.completion.targetID;
						questCounter.messageEventList.Add(questCounterMessageEvent);
					}
				}
				CounterValueConditionMode counterValueMode = step.action.completion.counterValueMode;
				requiredCounterValue = ((counterValueMode == CounterValueConditionMode.AtLeast) ? Mathf.Min(step.requiredCounterValue, step.fact.count) : Mathf.Max(step.requiredCounterValue, step.fact.count));
				questBuilder.AddCounterCondition(conditionNode, counterName, counterValueMode, requiredCounterValue);
				return;
			}
			string text2 = StringField.GetStringValue(completion.parameter).Replace("{TARGETENTITY}", targetEntity).Replace("{DOMAIN}", domainName);
			QuestMessageParticipant senderSpecifier = completion.senderSpecifier;
			StringField stringField = ((senderSpecifier == QuestMessageParticipant.Any) ? completion.senderID : new StringField(ReplaceStepTags(StringField.GetStringValue(completion.senderID), targetEntity, targetDescriptor, domainName, counterName, 0)));
			QuestMessageParticipant targetSpecifier = completion.targetSpecifier;
			StringField stringField2 = ((targetSpecifier == QuestMessageParticipant.Any) ? completion.targetID : new StringField(ReplaceStepTags(StringField.GetStringValue(completion.targetID), targetEntity, targetDescriptor, domainName, counterName, 0)));
			questBuilder.AddMessageCondition(conditionNode, senderSpecifier, stringField, targetSpecifier, stringField2, completion.message, new StringField(text2));
			if (StringField.GetStringValue(completion.message) == "Discuss Quest" || StringField.GetStringValue(completion.message) == "Discussed Quest")
			{
				if (!StringField.IsNullOrEmpty(stringField2))
				{
					conditionNode.speaker = stringField2;
				}
				else if (!StringField.IsNullOrEmpty(stringField))
				{
					conditionNode.speaker = stringField;
				}
			}
		}

		protected virtual QuestMessageParticipant GetSpecifier(StringField specifierID)
		{
			return GetSpecifier(QuestMessageParticipant.Other, specifierID);
		}

		protected virtual QuestMessageParticipant GetSpecifier(QuestMessageParticipant specifier, StringField specifierID)
		{
			if (specifier != QuestMessageParticipant.Other)
			{
				return specifier;
			}
			if (StringField.IsNullOrEmpty(specifierID))
			{
				return QuestMessageParticipant.Any;
			}
			if (specifierID.value == "{QUESTER}")
			{
				return QuestMessageParticipant.Quester;
			}
			if (specifierID.value == "{QUESTGIVERID}")
			{
				return QuestMessageParticipant.QuestGiver;
			}
			return QuestMessageParticipant.Other;
		}

		protected virtual void AddStepNodeText(QuestBuilder questBuilder, QuestNode conditionNode, QuestStateInfo state, string targetEntity, string targetDescriptor, string domainName, string counterName, int requiredCounterValue, PlanStep step, ActionStateText actionStateText)
		{
			AddStepNodeText(questBuilder, conditionNode, state, targetEntity, targetDescriptor, domainName, counterName, requiredCounterValue, step, actionStateText, isLastStepCompletion: false);
		}

		protected virtual void AddStepNodeText(QuestBuilder questBuilder, QuestNode conditionNode, QuestStateInfo state, string targetEntity, string targetDescriptor, string domainName, string counterName, int requiredCounterValue, PlanStep step, ActionStateText actionStateText, bool isLastStepCompletion)
		{
			string text = ReplaceStepTags(actionStateText.dialogueText.value, targetEntity, targetDescriptor, domainName, counterName, requiredCounterValue);
			if (!string.IsNullOrEmpty(text))
			{
				QuestContent item = questBuilder.CreateBodyContent(text);
				state.categorizedContentList[0].contentList.Add(item);
			}
			string text2 = ReplaceStepTags(actionStateText.journalText.value, targetEntity, targetDescriptor, domainName, counterName, requiredCounterValue);
			if (!(string.IsNullOrEmpty(text2) | isLastStepCompletion))
			{
				QuestContent item2 = questBuilder.CreateBodyContent(text2);
				state.categorizedContentList[1].contentList.Add(item2);
			}
			string text3 = ReplaceStepTags(actionStateText.hudText.value, targetEntity, targetDescriptor, domainName, counterName, requiredCounterValue);
			if (!string.IsNullOrEmpty(text3))
			{
				QuestContent item3 = questBuilder.CreateBodyContent(text3);
				state.categorizedContentList[2].contentList.Add(item3);
			}
		}

		protected virtual QuestNode AddReturnNode(QuestBuilder questBuilder, QuestNode previousNode, QuestEntity entity, string mainTargetEntity, string mainTargetDescriptor, string domainName, PlanStep goal, int rewardsContentIndex = 9999)
		{
			QuestGiver component = entity.GetComponent<QuestGiver>();
			StringField targetID;
			if (component != null)
			{
				targetID = component.id;
			}
			else
			{
				targetID = ((entity != null) ? entity.displayName : null);
			}
			QuestNode questNode = questBuilder.AddDiscussQuestNode(previousNode, QuestMessageParticipant.QuestGiver, targetID);
			questNode.id = new StringField("Return");
			previousNode = questNode;
			QuestStateInfo.ValidateStateInfoListCount(questNode.stateInfoList);
			string hudText = "{Return to} " + component.displayName;
			AddReturnNodeText(questBuilder, questNode, component, mainTargetEntity, mainTargetDescriptor, domainName, goal, hudText);
			QuestContentSet questContentSet = questNode.stateInfoList[1].categorizedContentList[0];
			List<QuestContent> offerContentList = questBuilder.quest.offerContentList;
			for (int i = rewardsContentIndex; i < offerContentList.Count; i++)
			{
				QuestContent questContent = offerContentList[i];
				QuestContent questContent2 = UnityEngine.Object.Instantiate(questContent);
				questContent.CloneSubassetsInto(questContent2);
				questContentSet.contentList.Add(questContent2);
			}
			List<QuestAction> actionList = questNode.GetStateInfo(QuestNodeState.Active).actionList;
			AddReturnNodeAlert(questBuilder, questNode, actionList, hudText);
			AddReturnNodeIndicators(questBuilder, questNode, actionList, entity);
			return previousNode;
		}

		protected virtual void AddReturnNodeText(QuestBuilder questBuilder, QuestNode returnNode, QuestGiver questGiver, string mainTargetEntity, string mainTargetDescriptor, string domainName, PlanStep goal, string hudText)
		{
			QuestStateInfo.ValidateCategorizedContentListCount(returnNode.stateInfoList[1].categorizedContentList);
			string text = ReplaceStepTags(StringField.GetStringValue(goal.action.actionText.successText), mainTargetEntity, mainTargetDescriptor, domainName, string.Empty, 0);
			QuestContent item = questBuilder.CreateBodyContent(text);
			returnNode.stateInfoList[1].categorizedContentList[0].contentList.Add(item);
			string text2 = "{Return to} " + questGiver.displayName?.ToString() + ".";
			QuestContent item2 = questBuilder.CreateBodyContent(text2);
			returnNode.stateInfoList[1].categorizedContentList[1].contentList.Add(item2);
			QuestContent item3 = questBuilder.CreateBodyContent(hudText);
			returnNode.stateInfoList[1].categorizedContentList[2].contentList.Add(item3);
		}

		protected virtual void AddReturnNodeAlert(QuestBuilder questBuilder, QuestNode returnNode, List<QuestAction> actionList, string hudText)
		{
			QuestAction item = questBuilder.CreateAlertAction(hudText);
			actionList.Add(item);
		}

		protected virtual void AddReturnNodeIndicators(QuestBuilder questBuilder, QuestNode returnNode, List<QuestAction> actionList, QuestEntity entity)
		{
			QuestAction item = questBuilder.CreateSetIndicatorAction(questBuilder.quest.id, entity.id, QuestIndicatorState.Talk);
			actionList.Add(item);
			item = questBuilder.CreateSetIndicatorAction(questBuilder.quest.id, entity.id, QuestIndicatorState.None);
			actionList = returnNode.GetStateInfo(QuestNodeState.True).actionList;
			actionList.Add(item);
		}

		protected virtual void AddRewardsNode(QuestBuilder questBuilder, int rewardsContentIndex = 9999)
		{
			QuestNode questNode = questBuilder.AddPassthroughNode(questBuilder.quest.startNode, "Rewards", "Rewards");
			QuestStateInfo.ValidateStateInfoListCount(questNode.stateInfoList);
			QuestContentSet questContentSet = questNode.stateInfoList[2].categorizedContentList[1];
			List<QuestContent> offerContentList = questBuilder.quest.offerContentList;
			for (int i = rewardsContentIndex; i < offerContentList.Count; i++)
			{
				QuestContent questContent = offerContentList[i];
				QuestContent questContent2 = UnityEngine.Object.Instantiate(questContent);
				questContent.CloneSubassetsInto(questContent2);
				questContentSet.contentList.Add(questContent2);
			}
		}

		protected virtual string ReplaceStepTags(string s, string targetEntity, string targetDescriptor, string domainName, string counterName, int counterValue)
		{
			return s.Replace("{#COUNTERNAME}", "{#" + counterName + "}").Replace("{#COUNTERGOAL}", counterValue.ToString()).Replace("{TARGETENTITY}", targetEntity)
				.Replace("{TARGETDESCRIPTOR}", targetDescriptor)
				.Replace("{DOMAIN}", domainName);
		}

		protected virtual void AddTagsToDictionary(TagDictionary tagDictionary, PlanStep goal)
		{
			if (tagDictionary != null && goal != null)
			{
				if (tagDictionary.dict == null)
				{
					tagDictionary.dict = new Dictionary<string, string>();
				}
				tagDictionary.dict["{DOMAIN}"] = StringField.GetStringValue(goal.fact.domainType.displayName);
				tagDictionary.dict["{ACTION}"] = StringField.GetStringValue(goal.action.displayName);
				tagDictionary.dict["{TARGET}"] = StringField.GetStringValue(goal.fact.entityType.displayName);
				tagDictionary.dict["{TARGETS}"] = StringField.GetStringValue(goal.fact.entityType.pluralDisplayName);
				tagDictionary.dict["{TARGETDESCRIPTOR}"] = goal.fact.entityType.GetDescriptor(goal.requiredCounterValue);
				if (goal.action.completion.mode == ActionCompletion.Mode.Counter)
				{
					tagDictionary.dict["{COUNTERGOAL}"] = goal.requiredCounterValue.ToString();
				}
			}
		}
	}
}
