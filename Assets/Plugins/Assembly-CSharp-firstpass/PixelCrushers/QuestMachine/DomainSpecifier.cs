using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class DomainSpecifier
	{
		[Tooltip("The type of domain being specified.")]
		[SerializeField]
		private DomainSpecifierType m_domainSpecifierType;

		[Tooltip("If Domain Specified Type is Other, this is the specified domain.")]
		[SerializeField]
		private DomainType m_domainType;

		public DomainSpecifierType domainSpecifierType
		{
			get
			{
				return m_domainSpecifierType;
			}
			set
			{
				m_domainSpecifierType = value;
			}
		}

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

		public string typeName
		{
			get
			{
				switch (domainSpecifierType)
				{
				case DomainSpecifierType.ThisEntityDomain:
					return "This Entity's Domain";
				case DomainSpecifierType.QuesterDomain:
					return "Quester's Domain";
				case DomainSpecifierType.QuestGiverDomain:
					return "Quest Giver's Domain";
				default:
					if (!(domainType != null))
					{
						return "Unspecified";
					}
					return domainType.name;
				}
			}
		}

		public DomainType GetDomainType(WorldModel worldModel)
		{
			return domainSpecifierType switch
			{
				DomainSpecifierType.ThisEntityDomain => worldModel.observed.domainType, 
				DomainSpecifierType.QuesterDomain => DomainType.playerDomainInstance, 
				DomainSpecifierType.QuestGiverDomain => worldModel.observer.domainType, 
				_ => domainType, 
			};
		}
	}
}
