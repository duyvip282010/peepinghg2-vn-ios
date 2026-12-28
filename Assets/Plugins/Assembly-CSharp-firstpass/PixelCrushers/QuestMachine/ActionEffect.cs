using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class ActionEffect
	{
		public enum Operation
		{
			Add = 0,
			Remove = 1
		}

		[SerializeField]
		private Operation m_operation;

		[SerializeField]
		private DomainSpecifier m_domainSpecifier;

		[SerializeField]
		private EntitySpecifier m_entitySpecifier;

		[SerializeField]
		private int m_count = 1;

		public Operation operation
		{
			get
			{
				return m_operation;
			}
			set
			{
				m_operation = value;
			}
		}

		public DomainSpecifier domainSpecifier
		{
			get
			{
				return m_domainSpecifier;
			}
			set
			{
				m_domainSpecifier = value;
			}
		}

		public EntitySpecifier entitySpecifier
		{
			get
			{
				return m_entitySpecifier;
			}
			set
			{
				m_entitySpecifier = value;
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
	}
}
