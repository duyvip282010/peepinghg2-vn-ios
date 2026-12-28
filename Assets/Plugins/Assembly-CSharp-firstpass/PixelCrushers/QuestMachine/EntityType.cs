using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class EntityType : ScriptableObject
	{
		[Tooltip("Description of this entity type.")]
		[TextArea]
		[SerializeField]
		private string m_description;

		[Tooltip("There is only one entity of this type.")]
		[SerializeField]
		private bool m_isUnique;

		[Tooltip("The display name of this entity type.")]
		[SerializeField]
		private StringField m_displayName;

		[Tooltip("The plural display name for multiples of this entity type.")]
		[SerializeField]
		private StringField m_pluralDisplayName;

		[Tooltip("The entity type's image may be shown in UIs.")]
		[SerializeField]
		private Sprite m_image;

		[Tooltip("The entity type's level, used to determine quest difficulty and rewards.")]
		[SerializeField]
		private int m_level = 1;

		[Tooltip("The faction that this entity type belongs to.")]
		[SerializeField]
		private Faction m_faction;

		[Tooltip("The entity type's parent types.")]
		[SerializeField]
		private List<EntityType> m_parents;

		[Tooltip("Functions that quest generators use to determine how urgently they must generate a quest about this entity.")]
		[SerializeField]
		private List<UrgencyFunction> m_urgencyFunctions;

		[Tooltip("Actions that can be performed on this entity type.")]
		[SerializeField]
		private List<Action> m_actions;

		[Tooltip("When planning an action, min count must be at least this many targets. Key is total number known; value is max number to require in action. Example: If NPC knows about 20 orcs, she might set the min limit to defeat 2 or more of them. Note: Actual count in action may be lower if target is still the most urgent but count is fewer than this value.")]
		[SerializeField]
		private AnimationCurve m_minCountInAction = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f), new Keyframe(2f, 2f), new Keyframe(20f, 2f));

		[Tooltip("When planning an action, limit max count to this many targets. Key is total number known; value is max number to require in action. Example: If NPC knows about 20 orcs, she might set the max limit to defeat at most 5 of them.")]
		[SerializeField]
		private AnimationCurve m_maxCountInAction = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(10f, 10f), new Keyframe(20f, 15f));

		[Tooltip("This entity type's drives. Used by quest generators to decide on targets and actions.")]
		[SerializeField]
		private List<DriveValue> m_driveValues = new List<DriveValue>();

		[Tooltip("Multiplier values for reward systems.")]
		[SerializeField]
		private float[] m_rewardMultipliers = new float[8] { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };

		[NonSerialized]
		private StringField m_internalAssetName;

		[NonSerialized]
		private StringField m_internalPluralDisplayName;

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

		public bool isUnique
		{
			get
			{
				return m_isUnique;
			}
			set
			{
				m_isUnique = value;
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

		public StringField pluralDisplayName
		{
			get
			{
				if (!StringField.IsNullOrEmpty(m_pluralDisplayName))
				{
					return m_pluralDisplayName;
				}
				if (StringField.IsNullOrEmpty(m_internalPluralDisplayName))
				{
					string text = displayName.ToString();
					text += (text.EndsWith("s") ? "es" : "s");
					m_internalPluralDisplayName = new StringField(text);
				}
				return m_internalPluralDisplayName;
			}
			set
			{
				m_pluralDisplayName = value;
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

		public int level
		{
			get
			{
				return m_level;
			}
			set
			{
				m_level = value;
			}
		}

		public Faction faction
		{
			get
			{
				return m_faction;
			}
			set
			{
				m_faction = value;
			}
		}

		public List<EntityType> parents
		{
			get
			{
				return m_parents;
			}
			set
			{
				m_parents = value;
			}
		}

		public List<UrgencyFunction> urgencyFunctions
		{
			get
			{
				return m_urgencyFunctions;
			}
			set
			{
				m_urgencyFunctions = value;
			}
		}

		public List<Action> actions
		{
			get
			{
				return m_actions;
			}
			set
			{
				m_actions = value;
			}
		}

		public AnimationCurve minCountInAction
		{
			get
			{
				return m_minCountInAction;
			}
			set
			{
				m_minCountInAction = value;
			}
		}

		public AnimationCurve maxCountInAction
		{
			get
			{
				return m_maxCountInAction;
			}
			set
			{
				m_maxCountInAction = value;
			}
		}

		public List<DriveValue> originalDriveValues
		{
			get
			{
				return m_driveValues;
			}
			set
			{
				m_driveValues = value;
			}
		}

		public List<DriveValue> driveValues
		{
			get
			{
				return QuestMachine.GetRuntimeDriveValues(this);
			}
			set
			{
				QuestMachine.SetRuntimeDriveValues(this, value);
			}
		}

		public string GetDescriptor(int count)
		{
			if (isUnique || count == 1)
			{
				return StringField.GetStringValue(displayName);
			}
			return count + " " + pluralDisplayName;
		}

		public Faction GetFaction()
		{
			if (this.faction != null)
			{
				return this.faction;
			}
			foreach (EntityType parent in parents)
			{
				Faction faction = parent.GetFaction();
				if (faction != null)
				{
					return faction;
				}
			}
			return null;
		}

		public List<UrgencyFunction> GetUrgencyFunctions()
		{
			List<UrgencyFunction> list = new List<UrgencyFunction>(urgencyFunctions);
			if (parents.Count > 0)
			{
				HashSet<EntityType> parentsChecked = new HashSet<EntityType>();
				for (int i = 0; i < parents.Count; i++)
				{
					AddParentUrgencyFunctions(parents[i], parentsChecked, list);
				}
			}
			return list;
		}

		private void AddParentUrgencyFunctions(EntityType parent, HashSet<EntityType> parentsChecked, List<UrgencyFunction> list)
		{
			if (parentsChecked.Contains(parent))
			{
				return;
			}
			parentsChecked.Add(parent);
			for (int i = 0; i < parent.urgencyFunctions.Count; i++)
			{
				UrgencyFunction item = parent.urgencyFunctions[i];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			for (int j = 0; j < parent.parents.Count; j++)
			{
				AddParentUrgencyFunctions(parent.parents[j], parentsChecked, list);
			}
		}

		public DriveValue LookupDriveValue(Drive drive)
		{
			return RecursivelyLookupDriveValue(drive, null);
		}

		private DriveValue RecursivelyLookupDriveValue(Drive drive, HashSet<EntityType> entitiesChecked)
		{
			if (drive == null || driveValues == null)
			{
				return null;
			}
			if (entitiesChecked != null && entitiesChecked.Contains(this))
			{
				return null;
			}
			for (int i = 0; i < driveValues.Count; i++)
			{
				DriveValue driveValue = driveValues[i];
				if (driveValue != null && driveValue.drive == drive)
				{
					return driveValue;
				}
			}
			if (parents.Count > 0)
			{
				if (entitiesChecked == null)
				{
					entitiesChecked = new HashSet<EntityType>();
				}
				entitiesChecked.Add(this);
				for (int j = 0; j < parents.Count; j++)
				{
					EntityType entityType = parents[j];
					if (!(entityType == null))
					{
						DriveValue driveValue2 = entityType.RecursivelyLookupDriveValue(drive, entitiesChecked);
						if (driveValue2 != null)
						{
							return driveValue2;
						}
					}
				}
			}
			return null;
		}

		public float GetRewardMultiplier(RewardMultiplier category)
		{
			if (RewardMultiplier.Default > category || (int)category >= m_rewardMultipliers.Length)
			{
				return 1f;
			}
			return m_rewardMultipliers[(int)category];
		}
	}
}
