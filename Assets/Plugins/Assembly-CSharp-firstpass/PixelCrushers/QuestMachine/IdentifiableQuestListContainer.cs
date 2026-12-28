using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class IdentifiableQuestListContainer : QuestListContainer, IQuestMachineID
	{
		[Tooltip("The ID that uniquely identifies this entity. If unassigned, uses Quest Entity's Display Name if present.")]
		[SerializeField]
		protected StringField m_id = new StringField();

		[Tooltip("The name shown in UIs. If unassigned, uses the Quest Entity's Display Name if present.")]
		[SerializeField]
		protected StringField m_displayName = new StringField();

		[Tooltip("The image shown in UIs. If unassigned, uses the Quest Entity's Image if present.")]
		[SerializeField]
		protected Sprite m_image;

		private StringField m_fallbackID;

		private StringField m_fallbackDisplayName;

		private QuestEntity m_questEntity;

		public bool hasInternallyAssignedID
		{
			get
			{
				if (StringField.IsNullOrEmpty(m_id))
				{
					return !StringField.IsNullOrEmpty(m_fallbackID);
				}
				return true;
			}
		}

		public bool hasInternallyAssignedDisplayName
		{
			get
			{
				if (StringField.IsNullOrEmpty(m_displayName))
				{
					return !StringField.IsNullOrEmpty(m_fallbackDisplayName);
				}
				return true;
			}
		}

		public StringField id
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_id))
				{
					return m_id;
				}
				if (StringField.IsNullOrEmpty(m_fallbackID))
				{
					m_fallbackID = ((questEntity != null && !StringField.IsNullOrEmpty(questEntity.id)) ? questEntity.id : new StringField(name));
				}
				return m_fallbackID;
			}
			set
			{
				m_id = value;
			}
		}

		public StringField displayName
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_displayName))
				{
					return m_displayName;
				}
				if (StringField.IsNullOrEmpty(m_fallbackDisplayName))
				{
					m_fallbackDisplayName = ((questEntity != null && !StringField.IsNullOrEmpty(questEntity.displayName)) ? questEntity.displayName : new StringField(name));
				}
				return m_fallbackDisplayName;
			}
			set
			{
				m_displayName = value;
			}
		}

		public Sprite image
		{
			get
			{
				if (!(m_image != null))
				{
					if (!(questEntity != null))
					{
						return null;
					}
					return questEntity.image;
				}
				return m_image;
			}
			set
			{
				m_image = value;
			}
		}

		protected QuestEntity questEntity
		{
			get
			{
				if (m_questEntity == null)
				{
					m_questEntity = GetComponentInChildren<QuestEntity>();
				}
				return m_questEntity;
			}
		}

		public override void OnEnable()
		{
			base.OnEnable();
			QuestMachine.RegisterQuestListContainer(this);
		}

		public override void OnDisable()
		{
			base.OnDisable();
			QuestMachine.UnregisterQuestListContainer(this);
		}
	}
}
