using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class QuestGenerator
	{
		public static int maxSimultaneousPlanners = 5;

		public static int maxGoalActionChecksPerFrame = 100;

		public static int maxStepsPerFrame = 100;

		public static int defaultMaxSearchDepth = 1000;

		public static bool detailedDebug = false;

		private int m_maxSearchDepth = defaultMaxSearchDepth;

		private List<PlanStep> masterStepList = new List<PlanStep>();

		private PlanToQuestBuilder m_planToQuestBuilder = new PlanToQuestBuilder();

		public int maxSearchDepth
		{
			get
			{
				return m_maxSearchDepth;
			}
			set
			{
				m_maxSearchDepth = value;
			}
		}

		private QuestEntity entity { get; set; }

		private StringField group { get; set; }

		private DomainType domainType { get; set; }

		private WorldModel worldModel { get; set; }

		private bool requireReturnToComplete { get; set; }

		private List<QuestContent> rewardsUIContents { get; set; }

		private List<RewardSystem> rewardSystems { get; set; }

		private UrgentFactSelectionMode goalSelectionMode { get; set; }

		private bool abandonable { get; set; }

		private string[] ignoreList { get; set; }

		private Coroutine coroutine { get; set; }

		private bool cancel { get; set; }

		private PlanStep goal { get; set; }

		private Motive motive { get; set; }

		private Plan plan { get; set; }

		public PlanToQuestBuilder planToQuestBuilder
		{
			get
			{
				return m_planToQuestBuilder;
			}
			set
			{
				m_planToQuestBuilder = value;
			}
		}

		public void GenerateQuest(QuestEntity entity, StringField group, DomainType domainType, WorldModel worldModel, bool requireReturnToComplete, List<QuestContent> rewardsUIContents, List<RewardSystem> rewardSystems, List<Quest> existingQuests, GeneratedQuestDelegate generatedQuest, UrgentFactSelectionMode goalSelectionMode, bool generateAbandonableQuests)
		{
			if (!(entity == null) && !(domainType == null) && worldModel != null)
			{
				coroutine = entity.StartCoroutine(GenerateQuestCoroutine(entity, group, domainType, worldModel, requireReturnToComplete, rewardsUIContents, rewardSystems, existingQuests, generatedQuest, goalSelectionMode, generateAbandonableQuests));
			}
		}

		public void CancelGeneration()
		{
			cancel = true;
		}

		private IEnumerator GenerateQuestCoroutine(QuestEntity entity, StringField group, DomainType domainType, WorldModel worldModel, bool requireReturnToComplete, List<QuestContent> rewardsUIContents, List<RewardSystem> rewardSystems, List<Quest> existingQuests, GeneratedQuestDelegate generatedQuest, UrgentFactSelectionMode goalSelectionMode, bool generateAbandonableQuests)
		{
			cancel = false;
			this.entity = entity;
			this.group = group;
			this.domainType = domainType;
			this.worldModel = worldModel;
			this.requireReturnToComplete = requireReturnToComplete;
			this.rewardsUIContents = rewardsUIContents;
			this.rewardSystems = rewardSystems;
			ignoreList = GenerateIgnoreList(existingQuests);
			this.goalSelectionMode = goalSelectionMode;
			abandonable = generateAbandonableQuests;
			masterStepList = new List<PlanStep>();
			goal = null;
			plan = null;
			Quest quest = null;
			worldModel.observer = new Fact(domainType, entity.entityType, 1);
			yield return DetermineGoal();
			if (!cancel && goal != null)
			{
				yield return GeneratePlan();
				if (!cancel && plan != null)
				{
					BackfillMinimumCounterValues();
					if (detailedDebug)
					{
						LogPlan(plan);
					}
					quest = planToQuestBuilder.ConvertPlanToQuest(entity, group, goal, motive, plan, requireReturnToComplete, rewardsUIContents, rewardSystems);
				}
			}
			if (abandonable && quest != null)
			{
				quest.isAbandonable = true;
			}
			generatedQuest(quest);
		}

		private string[] GenerateIgnoreList(List<Quest> existingQuests)
		{
			if (existingQuests == null || existingQuests.Count == 0)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < existingQuests.Count; i++)
			{
				if (!(existingQuests[i] == null))
				{
					string goalEntityTypeName = existingQuests[i].goalEntityTypeName;
					if (!string.IsNullOrEmpty(goalEntityTypeName) && !list.Contains(goalEntityTypeName))
					{
						list.Add(goalEntityTypeName);
					}
				}
			}
			return list.ToArray();
		}

		private IEnumerator DetermineGoal()
		{
			float num = this.worldModel.ComputeUrgency(goalSelectionMode, out var mostUrgentFacts, ignoreList, detailedDebug);
			Fact mostUrgentFact = ChooseWeightedMostUrgentFact(mostUrgentFacts);
			if (num <= 0f || mostUrgentFact == null)
			{
				if (QuestMachine.debug || detailedDebug)
				{
					Debug.Log("Quest Machine: [Generator] " + entity.displayName?.ToString() + ": No facts are currently urgent for " + entity.displayName?.ToString() + ". Not generating a new quest.", entity);
				}
				yield break;
			}
			if (QuestMachine.debug || detailedDebug)
			{
				Debug.Log("Quest Machine: [Generator] " + entity.displayName?.ToString() + ": Most urgent fact: " + mostUrgentFact.count + " " + mostUrgentFact.entityType.name + " in " + mostUrgentFact.domainType.name, entity);
			}
			float bestUrgency = float.PositiveInfinity;
			Action bestAction = null;
			Motive bestMotive = null;
			List<Action> actions = GetEntityActions(mostUrgentFact.entityType);
			if (actions == null)
			{
				yield break;
			}
			int numChecks = 0;
			for (int i = 0; i < actions.Count; i++)
			{
				numChecks++;
				if (numChecks > maxGoalActionChecksPerFrame)
				{
					numChecks = 0;
					yield return null;
				}
				Action action = actions[i];
				if (!(action == null))
				{
					WorldModel worldModel = new WorldModel(this.worldModel);
					worldModel.ApplyAction(mostUrgentFact, action);
					float num2 = worldModel.ComputeUrgency(out var _);
					Motive motive = ChooseBestMotive(action.motives);
					float num3 = ((motive != null) ? (num2 - GetDriveAlignment(motive.driveValues) * num2) : num2);
					if (num3 < bestUrgency)
					{
						bestUrgency = num3;
						bestAction = action;
						bestMotive = motive;
					}
				}
			}
			if (!(bestAction == null))
			{
				this.motive = bestMotive;
				goal = new PlanStep(mostUrgentFact, bestAction, ChooseRequiredCounterValue(mostUrgentFact));
				if (QuestMachine.debug || detailedDebug)
				{
					Debug.Log("Quest Machine: [Generator] " + entity.displayName?.ToString() + ": Goal: " + bestAction.name + " " + mostUrgentFact.count + " " + mostUrgentFact.entityType.name, entity);
				}
			}
		}

		private int ChooseRequiredCounterValue(Fact fact)
		{
			int minInclusive = Mathf.Min(fact.count, Mathf.CeilToInt(fact.entityType.minCountInAction.Evaluate(fact.count)));
			int num = Mathf.CeilToInt(fact.entityType.maxCountInAction.Evaluate(fact.count));
			return Random.Range(minInclusive, num + 1);
		}

		private Fact ChooseWeightedMostUrgentFact(Fact[] mostUrgentFacts)
		{
			if (mostUrgentFacts == null || mostUrgentFacts.Length == 0)
			{
				return null;
			}
			float num = 0f;
			foreach (Fact fact in mostUrgentFacts)
			{
				if (fact != null)
				{
					num += fact.urgency;
				}
			}
			float num2 = Random.value * num;
			float num3 = 0f;
			foreach (Fact fact2 in mostUrgentFacts)
			{
				if (fact2 != null)
				{
					float num4 = num3 + fact2.urgency;
					if (num3 <= num2 && num2 <= num4)
					{
						return fact2;
					}
				}
			}
			return null;
		}

		private Motive ChooseBestMotive(Motive[] motives)
		{
			if (motives == null)
			{
				return null;
			}
			Motive result = null;
			float num = float.NegativeInfinity;
			foreach (Motive motive in motives)
			{
				if (motive != null)
				{
					float driveAlignment = GetDriveAlignment(motive.driveValues);
					if (detailedDebug)
					{
						Debug.Log("Quest Machine: [Generator] Motive Alignment: entity=" + ((entity != null) ? entity.name : "null") + " motive=" + motive.text?.ToString() + " alignment=" + driveAlignment, entity);
					}
					if (driveAlignment > num)
					{
						num = driveAlignment;
						result = motive;
					}
				}
			}
			return result;
		}

		private float GetDriveAlignment(DriveValue[] driveValues)
		{
			if (driveValues == null)
			{
				return 0f;
			}
			float num = 0f;
			int num2 = 0;
			foreach (DriveValue driveValue in driveValues)
			{
				if (driveValue != null && !(driveValue.drive == null))
				{
					DriveValue driveValue2 = LookupEntityDriveValue(driveValue.drive);
					if (driveValue2 != null)
					{
						float num3 = Mathf.Abs(driveValue.value - driveValue2.value);
						float num4 = (200f - num3) / 200f;
						num += num4;
						num2++;
					}
				}
			}
			if (num2 != 0)
			{
				return num / (float)num2;
			}
			return 0f;
		}

		private DriveValue LookupEntityDriveValue(Drive drive)
		{
			if (drive == null || entity == null || entity.entityType == null)
			{
				return null;
			}
			return entity.entityType.LookupDriveValue(drive);
		}

		private IEnumerator GeneratePlan()
		{
			yield return BFS(worldModel, goal);
		}

		private IEnumerator BFS(WorldModel initialWorldModel, PlanStep goal)
		{
			yield return null;
			Queue<Plan> Q = new Queue<Plan>();
			Q.Enqueue(new Plan(null, null, initialWorldModel));
			int numStepsChecked = 0;
			int safeguard = 0;
			while (Q.Count > 0 && safeguard < maxSearchDepth)
			{
				safeguard++;
				numStepsChecked++;
				if (numStepsChecked > maxStepsPerFrame)
				{
					numStepsChecked = 0;
					yield return null;
				}
				Plan plan = Q.Dequeue();
				if (plan.worldModel.AreRequirementsMet(goal.action.requirements, goal.fact))
				{
					this.plan = new Plan(plan, goal, null);
					yield break;
				}
				PlanStep planStep = ((plan.steps.Count > 0) ? plan.steps[plan.steps.Count - 1] : null);
				foreach (Fact fact in plan.worldModel.facts)
				{
					List<Action> entityActions = GetEntityActions(fact.entityType);
					if (entityActions == null)
					{
						continue;
					}
					foreach (Action item2 in entityActions)
					{
						if (fact != null && !(fact.entityType == null) && !(item2 == null) && (planStep == null || fact != planStep.fact || !(item2 == planStep.action)) && plan.worldModel.AreRequirementsMet(item2.requirements))
						{
							WorldModel worldModel = new WorldModel(plan.worldModel);
							worldModel.ApplyAction(fact, item2);
							Plan item = new Plan(plan, GetStep(fact, item2), worldModel);
							Q.Enqueue(item);
						}
					}
				}
			}
			if (QuestMachine.debug || detailedDebug)
			{
				Debug.Log("Quest Machine: [Generator] Could not create quest. Exceeded safeguard while generating plan to " + goal.action.name + " " + goal.fact.entityType.name + ".", entity);
			}
		}

		private List<Action> GetEntityActions(EntityType entityType)
		{
			if (entityType == null)
			{
				return null;
			}
			if (entityType.parents == null || entityType.parents.Count == 0)
			{
				return entityType.actions;
			}
			List<Action> list = new List<Action>();
			List<EntityType> list2 = new List<EntityType>();
			Queue<EntityType> queue = new Queue<EntityType>();
			queue.Enqueue(entityType);
			int num = 0;
			while (queue.Count > 0 && num < 1000)
			{
				num++;
				EntityType entityType2 = queue.Dequeue();
				if (entityType2 == null)
				{
					continue;
				}
				list2.Add(entityType2);
				if (entityType2.parents != null)
				{
					for (int i = 0; i < entityType2.parents.Count; i++)
					{
						EntityType entityType3 = entityType2.parents[i];
						if (entityType3 != null && !list2.Contains(entityType3))
						{
							queue.Enqueue(entityType3);
						}
					}
				}
				if (entityType2.actions == null)
				{
					continue;
				}
				for (int j = 0; j < entityType2.actions.Count; j++)
				{
					Action action = entityType2.actions[j];
					if (action != null && !list.Contains(action))
					{
						list.Add(action);
					}
				}
			}
			return list;
		}

		private PlanStep GetStep(Fact fact, Action action)
		{
			foreach (PlanStep masterStep in masterStepList)
			{
				if (masterStep.fact == fact && masterStep.action == action)
				{
					return masterStep;
				}
			}
			PlanStep planStep = new PlanStep(fact, action);
			masterStepList.Add(planStep);
			return planStep;
		}

		private void BackfillMinimumCounterValues()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			for (int i = 0; i < plan.steps.Count; i++)
			{
				PlanStep planStep = plan.steps[i];
				if (planStep.action.completion.mode == ActionCompletion.Mode.Counter)
				{
					string stringValue = StringField.GetStringValue(planStep.action.completion.baseCounterName);
					int requiredValue = planStep.action.completion.requiredValue;
					if (!dictionary.ContainsKey(stringValue))
					{
						dictionary.Add(stringValue, requiredValue);
					}
					else
					{
						dictionary[stringValue] = Mathf.Max(dictionary[stringValue], requiredValue);
					}
				}
			}
			for (int j = 0; j < plan.steps.Count; j++)
			{
				PlanStep planStep2 = plan.steps[j];
				if (planStep2.action.completion.mode == ActionCompletion.Mode.Counter)
				{
					string stringValue2 = StringField.GetStringValue(planStep2.action.completion.baseCounterName);
					planStep2.requiredCounterValue = Mathf.Max(planStep2.requiredCounterValue, dictionary[stringValue2]);
				}
			}
		}

		private void LogPlan(Plan plan)
		{
			string text = "Quest Machine: [Generator] Plan (" + plan.steps.Count + " steps):\n";
			foreach (PlanStep step in plan.steps)
			{
				text = ((step.fact == null) ? (text + "   (null)\n") : (text + "   " + step.ToString() + "\n"));
			}
			Debug.Log(text);
		}
	}
}
