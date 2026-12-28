using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestGeneratorSettings
	{
		[Tooltip("Limit simultaneous quest-planning processes to this number to control CPU load.")]
		[SerializeField]
		private int m_maxSimultaneousPlanners = 5;

		[Tooltip("When evaluating urgency of known entities, check this many actions on the goal entity each frame. Decrease the value to prevent stutter at the cost of longer planning times.")]
		[SerializeField]
		private int m_maxGoalActionChecksPerFrame = 100;

		[Tooltip("When planning the steps needed to accomplish a quest, evaluate this many possible steps each frame. Decrease the value to prevent stutter at the cost of longer planning times.")]
		[SerializeField]
		private int m_maxStepsPerFrame = 100;

		[Tooltip("DomainType asset that abstractly represents the player's inventory.")]
		[SerializeField]
		private DomainType m_defaultPlayerDomainType;

		[Tooltip("How facts are evaluated for urgency, and number of top facts to choose from as potential goals for quests.")]
		[SerializeField]
		private UrgentFactSelectionMode m_goalSelectionMode = new UrgentFactSelectionMode(UrgentFactionSelectionCriterion.Weighted, 1);

		public int maxSimultaneousPlanners
		{
			get
			{
				return m_maxSimultaneousPlanners;
			}
			set
			{
				m_maxSimultaneousPlanners = value;
			}
		}

		public int maxGoalActionChecksPerFrame
		{
			get
			{
				return m_maxGoalActionChecksPerFrame;
			}
			set
			{
				m_maxGoalActionChecksPerFrame = value;
			}
		}

		public int maxStepsPerFrame
		{
			get
			{
				return m_maxStepsPerFrame;
			}
			set
			{
				m_maxStepsPerFrame = value;
			}
		}

		public DomainType defaultPlayerDomainType
		{
			get
			{
				return m_defaultPlayerDomainType;
			}
			set
			{
				m_defaultPlayerDomainType = value;
			}
		}

		public UrgentFactSelectionMode goalSelectionCriterion
		{
			get
			{
				return m_goalSelectionMode;
			}
			set
			{
				m_goalSelectionMode = value;
			}
		}
	}
}
