using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class EntitySpecifier
	{
		[Tooltip("The type of entity being specified.")]
		[SerializeField]
		private EntitySpecifierType m_entitySpecifierType;

		[Tooltip("If Other, this is the entity type.")]
		[SerializeField]
		private EntityType m_entityType;

		public EntitySpecifierType entitySpecifierType
		{
			get
			{
				return m_entitySpecifierType;
			}
			set
			{
				m_entitySpecifierType = value;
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

		public string typeName
		{
			get
			{
				switch (entitySpecifierType)
				{
				case EntitySpecifierType.ThisEntity:
					return "This Entity";
				case EntitySpecifierType.Quester:
					return "Quester";
				case EntitySpecifierType.QuestGiver:
					return "Quest Giver";
				default:
					if (!(entityType != null))
					{
						return "Unspecified";
					}
					return entityType.name;
				}
			}
		}

		public EntityType GetEntityType(WorldModel worldModel)
		{
			return entitySpecifierType switch
			{
				EntitySpecifierType.ThisEntity => worldModel.observed.entityType, 
				EntitySpecifierType.Quester => PlayerEntityType.instance, 
				EntitySpecifierType.QuestGiver => worldModel.observer.entityType, 
				_ => entityType, 
			};
		}
	}
}
