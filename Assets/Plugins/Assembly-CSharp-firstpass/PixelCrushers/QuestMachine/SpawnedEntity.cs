using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class SpawnedEntity : Saver
	{
		public delegate void SpawnedObjectDelegate(SpawnedEntity spawnedEntity);

		public string spawnerName { get; set; }

		public event SpawnedObjectDelegate disabled = delegate
		{
		};

		public override void OnDisable()
		{
			base.OnDisable();
			disabled(this);
		}

		public override string RecordData()
		{
			return spawnerName;
		}

		public override void ApplyData(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				spawnerName = s;
				Spawner spawner = Spawner.FindSpawner(spawnerName);
				if (spawner != null)
				{
					spawner.AddRestoredEntity(this);
				}
			}
		}
	}
}
