using System;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class DomainType : ScriptableObject
	{
		[TextArea]
		[SerializeField]
		private string m_description;

		[Tooltip("The display name of this entity type.")]
		[SerializeField]
		private StringField m_displayName;

		[HideInInspector]
		[SerializeField]
		private bool m_isPlayerDomain;

		[NonSerialized]
		private StringField m_internalAssetName;

		public string description
		{
			get
			{
				return m_description;
			}
			set
			{
				m_description = value;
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
				if (StringField.IsNullOrEmpty(m_internalAssetName))
				{
					m_internalAssetName = new StringField(name);
				}
				return m_internalAssetName;
			}
			set
			{
				m_displayName = value;
			}
		}

		public bool isPlayerDomain
		{
			get
			{
				return m_isPlayerDomain;
			}
			set
			{
				m_isPlayerDomain = value;
			}
		}

		public string typeName
		{
			get
			{
				if (!isPlayerDomain)
				{
					return name;
				}
				return "Player's Domain";
			}
		}

		public static DomainType playerDomainInstance { get; set; }

		private void OnEnable()
		{
			if (isPlayerDomain)
			{
				playerDomainInstance = this;
			}
		}

		public static void SetPlayerDomainInstance(DomainType newInstance)
		{
			if (newInstance != null)
			{
				playerDomainInstance = newInstance;
			}
			if (playerDomainInstance == null && Application.isPlaying)
			{
				playerDomainInstance = ScriptableObject.CreateInstance<DomainType>();
				playerDomainInstance.isPlayerDomain = true;
				playerDomainInstance.displayName = new StringField("Player");
				playerDomainInstance.description = "Represents the player's inventory.";
			}
		}
	}
}
