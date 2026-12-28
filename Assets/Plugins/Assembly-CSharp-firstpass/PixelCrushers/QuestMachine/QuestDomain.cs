using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestDomain : MonoBehaviour
	{
		[Tooltip("This domain's domain type.")]
		[SerializeField]
		private DomainType m_domainType;

		[Tooltip("Entities currently in the domain.")]
		[SerializeField]
		private List<QuestEntity> m_entities = new List<QuestEntity>();

		[SerializeField]
		private QuestEntityUnityEvent m_onEntityAdded = new QuestEntityUnityEvent();

		[SerializeField]
		private QuestEntityUnityEvent m_onEntityRemoved = new QuestEntityUnityEvent();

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

		public List<QuestEntity> entities
		{
			get
			{
				return m_entities;
			}
			set
			{
				m_entities = value;
			}
		}

		public UnityEvent<QuestEntity> onEntityAdded => m_onEntityAdded;

		public UnityEvent<QuestEntity> onEntityRemoved => m_onEntityRemoved;

		public void OnTriggerEnter(Collider other)
		{
			AddEntity(other.GetComponentInChildren<QuestEntity>());
		}

		public void OnTriggerExit(Collider other)
		{
			RemoveEntity(other.GetComponentInChildren<QuestEntity>());
		}

		public void OnTriggerEnter2D(Collider2D other)
		{
			AddEntity(other.GetComponentInChildren<QuestEntity>());
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			RemoveEntity(other.GetComponentInChildren<QuestEntity>());
		}

		public void AddEntity(QuestEntity entity)
		{
			if (entity != null && !entities.Contains(entity))
			{
				entities.Add(entity);
				entity.despawned += OnDespawned;
			}
			onEntityAdded.Invoke(entity);
		}

		public void RemoveEntity(QuestEntity entity)
		{
			onEntityRemoved.Invoke(entity);
			OnDespawned(entity);
		}

		private void OnDespawned(QuestEntity entity)
		{
			if (entity != null)
			{
				entities.Remove(entity);
				entity.despawned -= OnDespawned;
			}
		}

		public void AddEntitiesToWorldModel(WorldModel worldModel)
		{
			if (worldModel == null)
			{
				return;
			}
			for (int i = 0; i < entities.Count; i++)
			{
				QuestEntity questEntity = entities[i];
				if (!(questEntity == null))
				{
					worldModel.AddEntityType(domainType, questEntity.entityType);
				}
			}
		}
	}
}
