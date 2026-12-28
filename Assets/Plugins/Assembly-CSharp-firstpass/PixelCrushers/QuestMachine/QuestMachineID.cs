using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class QuestMachineID : MonoBehaviour, IQuestMachineID
	{
		[Tooltip("The ID that uniquely identifies this GameObject.")]
		[SerializeField]
		protected StringField m_id = new StringField();

		[Tooltip("The name shown in UIs.")]
		[SerializeField]
		protected StringField m_displayName = new StringField();

		[Tooltip("The image shown in UIs.")]
		[SerializeField]
		protected Sprite m_image;

		[Tooltip("Optional Quest List Container (e.g., Quest Journal) associated with this GameObject.")]
		[SerializeField]
		protected QuestListContainer m_questListContainer;

		private StringField m_fallbackID;

		private StringField m_fallbackDisplayName;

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
					m_fallbackID = new StringField(name);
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
					m_fallbackDisplayName = new StringField(name);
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
				return m_image;
			}
			set
			{
				m_image = value;
			}
		}

		public QuestListContainer questListContainer
		{
			get
			{
				return m_questListContainer;
			}
			set
			{
				m_questListContainer = value;
			}
		}
	}
}
