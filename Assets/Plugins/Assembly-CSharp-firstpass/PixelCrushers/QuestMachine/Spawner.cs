using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class Spawner : MonoBehaviour, IMessageHandler
	{
		[Serializable]
		public class PrefabInfo
		{
			public GameObject prefab;

			[Tooltip("Relative probability with which to spawn this prefab.")]
			public float weight = 1f;
		}

		[Serializable]
		public class PositionInfo
		{
			public enum PositionType
			{
				Radius = 0,
				Spawnpoints = 1
			}

			public enum Plane
			{
				X_Y = 0,
				X_Z = 1
			}

			[Tooltip("Position in a radius around the spawner or at specific spawnpoints.")]
			public PositionType positionType;

			[Tooltip("If radius, the maximum distance from spawner at which to spawn entities.")]
			public float radius = 10f;

			[Tooltip("If radius, the X-Z plane (3D) or X-Y plane (2D)")]
			public Plane plane = Plane.X_Z;

			[Tooltip("If Spawnpoints, place entities at these exact spawnpoints.")]
			public GameObject[] spawnpoints;
		}

		[Tooltip("Name by which Quest Machine can reference this spawner.")]
		[SerializeField]
		private StringField m_spawnerName = new StringField();

		[Tooltip("Prefabs to spawn.")]
		[SerializeField]
		private PrefabInfo[] m_prefabs = new PrefabInfo[0];

		[Tooltip("Where to spawn.")]
		[SerializeField]
		private PositionInfo m_positionInfo = new PositionInfo();

		[Tooltip("Entities that have been spawned.")]
		[SerializeField]
		private List<SpawnedEntity> m_spawnedEntities = new List<SpawnedEntity>();

		[Tooltip("Make spawned entities root objects instead of children of spawner.")]
		[SerializeField]
		private bool m_spawnAsRootObjects;

		[Tooltip("Minimum number of entities to spawn.")]
		[SerializeField]
		private int m_min = 1;

		[Tooltip("Maximum number of entities to spawn.")]
		[SerializeField]
		private int m_max = 5;

		[Tooltip("Once above the minimum, spawn one entity at this frequency in seconds.")]
		[SerializeField]
		private float m_spawnRate = 5f;

		[Tooltip("Start spawning as soon as this component starts.")]
		[SerializeField]
		private bool m_autoStart;

		[Tooltip("If Auto Start is ticked, wait for save data to be applied if loading a saved game or changing scenes.")]
		[SerializeField]
		private bool m_autoStartAfterSaveDataApplied;

		[Tooltip("Stop spawning as soon as the minimum number of entities has been reached.")]
		[SerializeField]
		private bool m_stopWhenMinReached = true;

		[Tooltip("Despawn all spawned entities when this component is destroyed.")]
		[SerializeField]
		private bool m_despawnOnDestroy;

		private int m_spawnCount;

		protected List<int> m_availablePositions = new List<int>();

		protected static List<Spawner> m_spawners = new List<Spawner>();

		public StringField spawnerName
		{
			get
			{
				return m_spawnerName;
			}
			set
			{
				m_spawnerName = value;
			}
		}

		public PrefabInfo[] prefabs
		{
			get
			{
				return m_prefabs;
			}
			set
			{
				m_prefabs = value;
			}
		}

		public PositionInfo positionInfo
		{
			get
			{
				return m_positionInfo;
			}
			set
			{
				m_positionInfo = value;
			}
		}

		public List<SpawnedEntity> spawnedEntities
		{
			get
			{
				return m_spawnedEntities;
			}
			set
			{
				m_spawnedEntities = value;
			}
		}

		public bool spawnAsRootObjects
		{
			get
			{
				return m_spawnAsRootObjects;
			}
			set
			{
				m_spawnAsRootObjects = value;
			}
		}

		public int min
		{
			get
			{
				return m_min;
			}
			set
			{
				m_min = value;
			}
		}

		public int max
		{
			get
			{
				return m_max;
			}
			set
			{
				m_max = value;
			}
		}

		public float spawnRate
		{
			get
			{
				return m_spawnRate;
			}
			set
			{
				m_spawnRate = value;
			}
		}

		public bool autoStart
		{
			get
			{
				return m_autoStart;
			}
			set
			{
				m_autoStart = value;
			}
		}

		public bool autoStartAfterSaveDataApplied
		{
			get
			{
				return m_autoStartAfterSaveDataApplied;
			}
			set
			{
				m_autoStartAfterSaveDataApplied = value;
			}
		}

		public bool stopWhenMinReached
		{
			get
			{
				return m_stopWhenMinReached;
			}
			set
			{
				m_stopWhenMinReached = value;
			}
		}

		public bool despawnOnDestroy
		{
			get
			{
				return m_despawnOnDestroy;
			}
			set
			{
				m_despawnOnDestroy = value;
			}
		}

		protected int spawnCount
		{
			get
			{
				return m_spawnCount;
			}
			set
			{
				m_spawnCount = value;
			}
		}

		protected virtual void Awake()
		{
			m_spawners.Add(this);
		}

		protected virtual void Start()
		{
			RegisterWithMessageSystem();
			if (autoStart)
			{
				if (autoStartAfterSaveDataApplied && SaveSystem.hasInstance)
				{
					StartCoroutine(StartSpawningAfterSaveDataApplied());
				}
				else
				{
					StartSpawning();
				}
			}
		}

		protected virtual IEnumerator StartSpawningAfterSaveDataApplied()
		{
			for (int i = 0; i <= 2 * SaveSystem.framesToWaitBeforeApplyData; i++)
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
			StartSpawning();
		}

		protected virtual void OnDestroy()
		{
			m_spawners.Remove(this);
			UnregisterWithMessageSystem();
			if (despawnOnDestroy)
			{
				DespawnAll();
			}
		}

		public static Spawner FindSpawner(string spawnerName)
		{
			return m_spawners.Find((Spawner spawner) => object.Equals(spawner.spawnerName, spawnerName));
		}

		protected virtual void RegisterWithMessageSystem()
		{
			MessageSystem.AddListener(this, "Start Spawner", spawnerName);
			MessageSystem.AddListener(this, "Stop Spawner", spawnerName);
			MessageSystem.AddListener(this, "Despawn Spawner", spawnerName);
		}

		protected virtual void UnregisterWithMessageSystem()
		{
			MessageSystem.RemoveListener(this);
		}

		public virtual void OnMessage(MessageArgs messageArgs)
		{
			switch (messageArgs.message)
			{
			case "Start Spawner":
				StartSpawning();
				break;
			case "Stop Spawner":
				StopSpawning();
				break;
			case "Despawn Spawner":
				DespawnAll();
				break;
			}
		}

		public virtual void StartSpawning()
		{
			StartCoroutine(SpawnCoroutine());
		}

		public virtual void StopSpawning()
		{
			StopAllCoroutines();
		}

		public virtual void DespawnAll()
		{
			StopAllCoroutines();
			for (int i = 0; i < spawnedEntities.Count; i++)
			{
				SpawnedEntity spawnedEntity = spawnedEntities[i];
				if (!(spawnedEntity == null))
				{
					spawnedEntity.disabled -= OnSpawnedEntityDisabled;
					RemoveSpawnedEntity(spawnedEntity);
					DespawnEntity(spawnedEntity);
				}
			}
			spawnCount = 0;
		}

		protected virtual IEnumerator SpawnCoroutine()
		{
			SetupSpawnpoints();
			WaitForSeconds secondsToWait = new WaitForSeconds(spawnRate);
			while (true)
			{
				for (int i = spawnCount; i < min; i++)
				{
					SpawnAndPlaceEntity();
				}
				if (stopWhenMinReached)
				{
					break;
				}
				yield return secondsToWait;
				if (spawnCount < max)
				{
					SpawnAndPlaceEntity();
				}
			}
		}

		protected virtual void SetupSpawnpoints()
		{
			if (positionInfo.positionType == PositionInfo.PositionType.Radius)
			{
				spawnCount = spawnedEntities.Count;
				for (int i = 0; i < spawnedEntities.Count; i++)
				{
					SpawnedEntity spawnedEntity = spawnedEntities[i];
					if (!(spawnedEntity == null))
					{
						spawnedEntity.disabled -= OnSpawnedEntityDisabled;
						spawnedEntity.disabled += OnSpawnedEntityDisabled;
					}
				}
				return;
			}
			for (int j = spawnedEntities.Count; j < positionInfo.spawnpoints.Length; j++)
			{
				spawnedEntities.Add(null);
			}
			for (int k = 0; k < positionInfo.spawnpoints.Length; k++)
			{
				GameObject gameObject = positionInfo.spawnpoints[k];
				if (!(gameObject == null))
				{
					SpawnedEntity component = gameObject.GetComponent<SpawnedEntity>();
					if (component != null)
					{
						RemoveSpawnedEntity(spawnedEntities[k]);
						spawnedEntities[k] = component;
						component.disabled -= OnSpawnedEntityDisabled;
						component.disabled += OnSpawnedEntityDisabled;
						GameObject gameObject2 = new GameObject("Spawnpoint " + k);
						gameObject2.transform.SetParent(transform);
						gameObject2.transform.position = component.transform.position;
						gameObject2.transform.rotation = component.transform.rotation;
						positionInfo.spawnpoints[k] = gameObject2;
						spawnCount++;
					}
				}
			}
		}

		public virtual void AddRestoredEntity(SpawnedEntity spawnedEntity)
		{
			if (!(spawnedEntity == null))
			{
				spawnedEntities.Add(spawnedEntity);
				spawnedEntity.disabled -= OnSpawnedEntityDisabled;
				spawnedEntity.disabled += OnSpawnedEntityDisabled;
				spawnCount++;
			}
		}

		protected virtual void SpawnAndPlaceEntity()
		{
			if (IsThereSpaceForEntity())
			{
				SpawnedEntity spawnedEntity = SpawnEntity();
				if (!(spawnedEntity == null))
				{
					spawnedEntity.disabled -= OnSpawnedEntityDisabled;
					spawnedEntity.disabled += OnSpawnedEntityDisabled;
					PlaceSpawnedEntity(spawnedEntity);
				}
			}
		}

		protected virtual bool IsThereSpaceForEntity()
		{
			if (positionInfo.positionType == PositionInfo.PositionType.Radius)
			{
				return true;
			}
			for (int i = 0; i < spawnedEntities.Count; i++)
			{
				if (spawnedEntities[i] == null)
				{
					return true;
				}
			}
			return false;
		}

		protected virtual void PlaceSpawnedEntity(SpawnedEntity spawnedEntity)
		{
			if (!(spawnedEntity == null))
			{
				if (positionInfo.positionType == PositionInfo.PositionType.Radius)
				{
					PlaceSpawnedEntityInRadius(spawnedEntity);
				}
				else
				{
					PlaceSpawnedEntityInSpawnpoint(spawnedEntity);
				}
			}
		}

		protected void PlaceSpawnedEntityInRadius(SpawnedEntity spawnedEntity)
		{
			float num = UnityEngine.Random.Range(0f - positionInfo.radius, positionInfo.radius);
			float num2 = UnityEngine.Random.Range(0f - positionInfo.radius, positionInfo.radius);
			Vector3 position = ((positionInfo.plane == PositionInfo.Plane.X_Z) ? new Vector3(transform.position.x + num, transform.position.y, transform.position.z + num2) : new Vector3(transform.position.x + num, transform.position.y + num2, transform.position.z));
			spawnedEntity.transform.position = position;
			spawnedEntities.Add(spawnedEntity);
		}

		protected virtual void PlaceSpawnedEntityInSpawnpoint(SpawnedEntity spawnedEntity)
		{
			m_availablePositions.Clear();
			for (int i = 0; i < spawnedEntities.Count; i++)
			{
				if (spawnedEntities[i] == null)
				{
					m_availablePositions.Add(i);
				}
			}
			if (m_availablePositions.Count != 0)
			{
				int num = m_availablePositions[UnityEngine.Random.Range(0, m_availablePositions.Count - 1)];
				spawnedEntities[num] = spawnedEntity;
				GameObject gameObject = positionInfo.spawnpoints[Mathf.Min(num, positionInfo.spawnpoints.Length - 1)];
				if (gameObject != null)
				{
					spawnedEntity.transform.position = gameObject.transform.position;
					spawnedEntity.transform.rotation = gameObject.transform.rotation;
				}
			}
		}

		protected virtual void RemoveSpawnedEntity(SpawnedEntity spawnedEntity)
		{
			if (spawnedEntity == null)
			{
				return;
			}
			spawnCount--;
			if (positionInfo.positionType == PositionInfo.PositionType.Radius)
			{
				spawnedEntities.Remove(spawnedEntity);
				return;
			}
			for (int i = 0; i < spawnedEntities.Count; i++)
			{
				if (spawnedEntities[i] == spawnedEntity)
				{
					spawnedEntities[i] = null;
				}
			}
		}

		protected virtual SpawnedEntity SpawnEntity()
		{
			PrefabInfo prefabInfo = ChooseWeightedRandomPrefab();
			if (prefabInfo == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogWarning("Quest Machine: A prefab entry is blank in this spawner. Not spawning.", this);
				}
				return null;
			}
			spawnCount++;
			GameObject gameObject = InstantiateEntity(prefabInfo.prefab);
			gameObject.transform.SetParent(m_spawnAsRootObjects ? null : transform);
			SpawnedEntity spawnedEntity = gameObject.GetComponent<SpawnedEntity>() ?? gameObject.AddComponent<SpawnedEntity>();
			spawnedEntity.spawnerName = StringField.GetStringValue(spawnerName);
			return spawnedEntity;
		}

		protected virtual PrefabInfo ChooseWeightedRandomPrefab()
		{
			if (prefabs == null || prefabs.Length == 0)
			{
				return null;
			}
			float num = 0f;
			for (int i = 0; i < prefabs.Length; i++)
			{
				if (prefabs[i] != null)
				{
					num += prefabs[i].weight;
				}
			}
			float num2 = UnityEngine.Random.Range(0f, num);
			for (int j = 0; j < prefabs.Length; j++)
			{
				if (prefabs[j] != null)
				{
					num2 -= prefabs[j].weight;
					if (num2 <= 0f)
					{
						return prefabs[j];
					}
				}
			}
			return prefabs[0];
		}

		protected virtual void DespawnEntity(SpawnedEntity spawnedEntity)
		{
			DestroyEntity(spawnedEntity.gameObject);
		}

		protected virtual GameObject InstantiateEntity(GameObject prefab)
		{
			return UnityEngine.Object.Instantiate(prefab);
		}

		protected virtual void DestroyEntity(GameObject go)
		{
			UnityEngine.Object.Destroy(go);
		}

		protected virtual void OnSpawnedEntityDisabled(SpawnedEntity spawnedEntity)
		{
			RemoveSpawnedEntity(spawnedEntity);
		}
	}
}
