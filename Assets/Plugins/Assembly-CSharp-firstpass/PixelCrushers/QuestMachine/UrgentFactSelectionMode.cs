using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public struct UrgentFactSelectionMode
	{
		[Tooltip("How to weight urgencies of facts in world model. Higher urgency facts are more likely to get quests.")]
		[SerializeField]
		private UrgentFactionSelectionCriterion m_criterion;

		[Tooltip("Number of top-urgency facts to consider when choosing a fact to create a quest about.")]
		[SerializeField]
		private int m_max;

		public static UrgentFactSelectionMode mostUrgent = new UrgentFactSelectionMode(UrgentFactionSelectionCriterion.Weighted, 1);

		public UrgentFactionSelectionCriterion criterion
		{
			get
			{
				return m_criterion;
			}
			set
			{
				m_criterion = value;
			}
		}

		public int max
		{
			get
			{
				return m_max;
			}
			set
			{
				m_max = value;
			}
		}

		public UrgentFactSelectionMode(UrgentFactionSelectionCriterion criterion, int max)
		{
			m_criterion = criterion;
			m_max = max;
		}

		public float AdjustUrgency(float urgency)
		{
			return criterion switch
			{
				UrgentFactionSelectionCriterion.WeightedSquared => urgency * urgency, 
				UrgentFactionSelectionCriterion.EqualWeight => 1f, 
				UrgentFactionSelectionCriterion.SameAsGlobalSetting => ((QuestMachineConfiguration.instance != null) ? QuestMachineConfiguration.instance.generatorSettings.goalSelectionCriterion : mostUrgent).criterion switch
				{
					UrgentFactionSelectionCriterion.WeightedSquared => urgency * urgency, 
					UrgentFactionSelectionCriterion.EqualWeight => 1f, 
					_ => urgency, 
				}, 
				_ => urgency, 
			};
		}
	}
}
