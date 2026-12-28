using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestEntity : MonoBehaviour, IQuestMachineID
	{
		public delegate void EntityDelegate(QuestEntity entity);

		[Tooltip("This entity's entity type.")]
		[SerializeField]
		private EntityType m_entityType;

		private StringField m_fallbackDisplayName;

		private IdentifiableQuestListContainer m_questListContainer;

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

		public bool hasInternallyAssignedID => entityType != null;

		public bool hasInternallyAssignedDisplayName => entityType != null;

		public StringField id
		{
			get
			{
				if (m_questListContainer != null && m_questListContainer.hasInternallyAssignedID)
				{
					return m_questListContainer.id;
				}
				if (entityType != null && !StringField.IsNullOrEmpty(entityType.displayName))
				{
					return entityType.displayName;
				}
				if (m_fallbackDisplayName == null)
				{
					m_fallbackDisplayName = new StringField((entityType != null) ? entityType.name : name);
				}
				return m_fallbackDisplayName;
			}
		}

		public StringField displayName
		{
			get
			{
				if (m_questListContainer != null && m_questListContainer.hasInternallyAssignedDisplayName)
				{
					return m_questListContainer.displayName;
				}
				if (entityType != null && !StringField.IsNullOrEmpty(entityType.displayName))
				{
					return entityType.displayName;
				}
				if (m_fallbackDisplayName == null)
				{
					m_fallbackDisplayName = new StringField((entityType != null) ? entityType.name : name);
				}
				return m_fallbackDisplayName;
			}
		}

		public Sprite image
		{
			get
			{
				if (!(entityType != null))
				{
					return null;
				}
				return entityType.image;
			}
		}

		public event EntityDelegate despawned = delegate
		{
		};

		public virtual void Awake()
		{
			m_questListContainer = GetComponent<IdentifiableQuestListContainer>();
		}

		public virtual void OnDisable()
		{
			despawned(this);
		}

		public virtual void OnDestroy()
		{
			despawned(this);
		}
	}
}
