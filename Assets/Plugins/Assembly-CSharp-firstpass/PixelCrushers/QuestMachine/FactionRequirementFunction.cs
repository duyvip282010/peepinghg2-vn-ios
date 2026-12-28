using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class FactionRequirementFunction : RequirementFunction
	{
		[Tooltip("The judging entity.")]
		[SerializeField]
		private EntitySpecifier m_judge;

		[Tooltip("The entity being judged.")]
		[SerializeField]
		private EntitySpecifier m_subject;

		[Tooltip("The minimum required faction.")]
		[Range(-100f, 100f)]
		[SerializeField]
		private float m_minFaction;

		[Tooltip("The maximum required faction.")]
		[Range(-100f, 100f)]
		[SerializeField]
		private float m_maxFaction = 50f;

		public EntitySpecifier judge
		{
			get
			{
				return m_judge;
			}
			set
			{
				m_judge = value;
			}
		}

		public EntitySpecifier subject
		{
			get
			{
				return m_subject;
			}
			set
			{
				m_subject = value;
			}
		}

		public float minFaction
		{
			get
			{
				return m_minFaction;
			}
			set
			{
				m_minFaction = value;
			}
		}

		public float maxFaction
		{
			get
			{
				return m_maxFaction;
			}
			set
			{
				m_maxFaction = value;
			}
		}

		public override string typeName => "Faction " + ((judge != null) ? judge.typeName : "Unspecified") + "->" + ((subject != null) ? subject.typeName : "Unspecified") + " is [" + minFaction + "," + maxFaction + "]";

		public override bool IsTrue(WorldModel worldModel)
		{
			if (judge == null || subject == null)
			{
				return false;
			}
			Faction faction = judge.GetEntityType(worldModel).GetFaction();
			Faction faction2 = subject.GetEntityType(worldModel).GetFaction();
			float affinity = faction.GetAffinity(faction2);
			if (minFaction <= affinity)
			{
				return affinity <= maxFaction;
			}
			return false;
		}
	}
}
