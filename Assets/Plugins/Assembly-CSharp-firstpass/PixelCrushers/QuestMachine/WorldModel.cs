using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class WorldModel
	{
		[SerializeField]
		private Fact m_observer;

		[SerializeField]
		private Fact m_observed;

		[SerializeField]
		private List<Fact> m_facts = new List<Fact>();

		public Fact observer
		{
			get
			{
				return m_observer;
			}
			set
			{
				m_observer = value;
			}
		}

		public Fact observed
		{
			get
			{
				return m_observed;
			}
			set
			{
				m_observed = value;
			}
		}

		public List<Fact> facts
		{
			get
			{
				return m_facts;
			}
			set
			{
				m_facts = value;
			}
		}

		public WorldModel(Fact observer)
		{
			this.observer = observer;
		}

		public WorldModel(WorldModel source)
		{
			observer = new Fact(source.observer);
			observed = new Fact(source.observed);
			foreach (Fact fact in source.facts)
			{
				facts.Add(new Fact(fact));
			}
		}

		public Fact FindFact(DomainType domainType, EntityType entityType)
		{
			return facts.Find((Fact f) => f.domainType == domainType && f.entityType == entityType);
		}

		public bool ContainsFact(DomainType domainType, EntityType entityType, int min, int max)
		{
			Fact fact = FindFact(domainType, entityType);
			if (fact != null && min <= fact.count)
			{
				return fact.count <= max;
			}
			return false;
		}

		public void AddEntityType(DomainType domainType, EntityType entityType, int count = 1)
		{
			if (!(domainType == null) && !(entityType == null))
			{
				Fact fact = FindFact(domainType, entityType);
				if (fact != null)
				{
					fact.count += count;
				}
				else
				{
					facts.Add(new Fact(domainType, entityType, count));
				}
			}
		}

		public void RemoveEntityType(DomainType domainType, EntityType entityType, int count = 1)
		{
			Fact fact = FindFact(domainType, entityType);
			if (fact != null)
			{
				if (count < fact.count)
				{
					fact.count -= count;
				}
				else
				{
					facts.Remove(fact);
				}
			}
		}

		public void AddFact(Fact fact)
		{
			Fact fact2 = FindFact(fact.domainType, fact.entityType);
			if (fact2 != null)
			{
				fact2.count = Mathf.Max(fact2.count, fact.count);
			}
			else
			{
				facts.Add(new Fact(fact));
			}
		}

		public void RemoveFact(Fact fact)
		{
			Fact fact2 = FindFact(fact.domainType, fact.entityType);
			if (fact2 != null)
			{
				if (fact.count < fact2.count)
				{
					fact2.count -= fact.count;
				}
				else
				{
					facts.Remove(fact2);
				}
			}
		}

		public float ComputeUrgency(UrgentFactSelectionMode factSelectionMode, out Fact[] mostUrgentFacts, string[] ignoreList = null, bool debug = false)
		{
			List<Fact> list = new List<Fact>();
			Fact fact = null;
			int max = factSelectionMode.max;
			float num = 0f;
			float num2 = float.NegativeInfinity;
			string text = (QuestMachine.debug ? ("WORLD MODEL: (observer:" + observer.entityType.name + ")\n") : string.Empty);
			for (int i = 0; i < facts.Count; i++)
			{
				Fact fact2 = facts[i];
				if (fact2 == null || fact2.entityType == null || ShouldIgnore(fact2.entityType.name, ignoreList))
				{
					continue;
				}
				observed = fact2;
				float factUrgency = GetFactUrgency(fact2);
				factUrgency = (fact2.urgency = factSelectionMode.AdjustUrgency(factUrgency));
				num += factUrgency;
				if (factUrgency > 0f && (list.Count < max || factUrgency > num2))
				{
					if (list.Count >= max)
					{
						list.RemoveAt(0);
					}
					bool flag = false;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].urgency > factUrgency)
						{
							list.Insert(j, fact2);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add(fact2);
					}
					fact = fact2;
					num2 = list[0].urgency;
				}
				if (debug)
				{
					text += string.Format("Domain:{0}, EntityType:{1}, Count:{2}\n", new object[3]
					{
						fact2.domainType.name,
						fact2.entityType.name,
						fact2.count
					});
					text += $"   Urgency:{factUrgency}\n";
				}
			}
			fact = ((list.Count > 0) ? list[list.Count - 1] : null);
			if (debug)
			{
				if (fact != null)
				{
					text += $"MOST URGENT: Domain:{fact.domainType.name}, EntityType:{fact.entityType.name}, Count:{fact.count}, Urgency:{num2}\n";
				}
				text += $"CUMULATIVE URGENCY: {num}";
				Debug.Log(text);
			}
			mostUrgentFacts = list.ToArray();
			return num;
		}

		public float ComputeUrgency(out Fact mostUrgentFact, string[] ignoreList = null)
		{
			float result = ComputeUrgency(UrgentFactSelectionMode.mostUrgent, out var mostUrgentFacts, ignoreList);
			mostUrgentFact = ((mostUrgentFacts.Length != 0) ? mostUrgentFacts[0] : null);
			return result;
		}

		public float GetFactUrgency(Fact fact)
		{
			if (fact == null || fact.entityType == null || fact.entityType.urgencyFunctions == null)
			{
				return 0f;
			}
			float num = 0f;
			foreach (UrgencyFunction urgencyFunction in fact.entityType.GetUrgencyFunctions())
			{
				if (!(urgencyFunction == null))
				{
					num += urgencyFunction.Compute(this);
				}
			}
			return num;
		}

		private bool ShouldIgnore(string entityTypeName, string[] ignoreList)
		{
			if (string.IsNullOrEmpty(entityTypeName) || ignoreList == null)
			{
				return false;
			}
			for (int i = 0; i < ignoreList.Length; i++)
			{
				if (string.Equals(entityTypeName, ignoreList[i]))
				{
					return true;
				}
			}
			return false;
		}

		public void ApplyAction(Fact fact, Action action)
		{
			observed = fact;
			ActionEffect[] effects = action.effects;
			foreach (ActionEffect actionEffect in effects)
			{
				DomainType domainType = actionEffect.domainSpecifier.GetDomainType(this);
				EntityType entityType = actionEffect.entitySpecifier.GetEntityType(this);
				switch (actionEffect.operation)
				{
				case ActionEffect.Operation.Add:
					AddEntityType(domainType, entityType, actionEffect.count);
					break;
				case ActionEffect.Operation.Remove:
					RemoveEntityType(domainType, entityType, actionEffect.count);
					break;
				}
			}
		}

		public bool AreRequirementsMet(ActionRequirement[] requirements)
		{
			if (requirements != null)
			{
				foreach (ActionRequirement actionRequirement in requirements)
				{
					bool flag = ContainsFact(actionRequirement.domainSpecifier.GetDomainType(this), actionRequirement.entitySpecifier.GetEntityType(this), actionRequirement.min, actionRequirement.max);
					if (!actionRequirement.not && !flag)
					{
						return false;
					}
					if (actionRequirement.not & flag)
					{
						return false;
					}
					if (actionRequirement.requirementFunction != null && !actionRequirement.requirementFunction.IsTrue(this))
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool AreRequirementsMet(ActionRequirement[] requirements, Fact fact)
		{
			Fact fact2 = observed;
			observed = fact;
			try
			{
				if (requirements != null)
				{
					foreach (ActionRequirement actionRequirement in requirements)
					{
						DomainType domainType = actionRequirement.domainSpecifier.GetDomainType(this);
						EntityType entityType = actionRequirement.entitySpecifier.GetEntityType(this);
						bool flag = ContainsFact(domainType, entityType, actionRequirement.min, actionRequirement.max);
						if (!actionRequirement.not && !flag)
						{
							return false;
						}
						if (actionRequirement.not & flag)
						{
							return false;
						}
						if (actionRequirement.requirementFunction != null && !actionRequirement.requirementFunction.IsTrue(this))
						{
							return false;
						}
					}
				}
				return true;
			}
			finally
			{
				observed = fact2;
			}
		}
	}
}
