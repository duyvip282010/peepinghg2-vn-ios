using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class Fact
	{
		[SerializeField]
		private DomainType m_domainType;

		[SerializeField]
		private EntityType m_entityType;

		[SerializeField]
		private int m_count;

		private float m_urgency;

		public DomainType domainType
		{
			get
			{
				return m_domainType;
			}
			set
			{
				m_domainType = value;
			}
		}

		public EntityType entityType
		{
			get
			{
				return m_entityType;
			}
			set
			{
				m_entityType = value;
			}
		}

		public int count
		{
			get
			{
				return m_count;
			}
			set
			{
				m_count = value;
			}
		}

		public float urgency
		{
			get
			{
				return m_urgency;
			}
			set
			{
				m_urgency = value;
			}
		}

		public Fact(DomainType domainType, EntityType entityType, int count, float urgency = 0f)
		{
			this.domainType = domainType;
			this.entityType = entityType;
			this.count = count;
			this.urgency = urgency;
		}

		public Fact(Fact source)
		{
			domainType = source.domainType;
			entityType = source.entityType;
			count = source.count;
			urgency = source.urgency;
		}
	}
}
