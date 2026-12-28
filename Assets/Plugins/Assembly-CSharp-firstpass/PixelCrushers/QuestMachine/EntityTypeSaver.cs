using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class EntityTypeSaver : Saver
	{
		[Serializable]
		public class DriveValueData
		{
			public List<float> values = new List<float>();
		}

		[Serializable]
		public class Data
		{
			public List<DriveValueData> entities = new List<DriveValueData>();
		}

		[Tooltip("Save runtime-changeable values of these entity types.")]
		[SerializeField]
		private EntityType[] m_entityTypes = new EntityType[0];

		public EntityType[] entityTypes
		{
			get
			{
				return m_entityTypes;
			}
			set
			{
				m_entityTypes = value;
			}
		}

		public override string RecordData()
		{
			Data data = new Data();
			for (int i = 0; i < entityTypes.Length; i++)
			{
				EntityType entityType = entityTypes[i];
				DriveValueData driveValueData = new DriveValueData();
				if (entityType != null)
				{
					for (int j = 0; j < entityType.driveValues.Count; j++)
					{
						driveValueData.values.Add(entityType.driveValues[j].value);
					}
				}
				data.entities.Add(driveValueData);
			}
			return SaveSystem.Serialize(data);
		}

		public override void ApplyData(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return;
			}
			Data data = SaveSystem.Deserialize<Data>(s);
			if (data == null)
			{
				return;
			}
			for (int i = 0; i < entityTypes.Length; i++)
			{
				EntityType entityType = entityTypes[i];
				if (!(entityType == null))
				{
					for (int j = 0; j < entityType.driveValues.Count; j++)
					{
						entityType.driveValues[j].value = data.entities[i].values[j];
					}
				}
			}
		}
	}
}
