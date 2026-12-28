using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.ObjectPool.Unity
{
	public class SimpleGameObjectPoolMono : MonoBehaviour
	{
		public delegate void PoolChangedEventHandler(SimplePooledGameObjectMono obj);

		[Tooltip("要用物件池管理的物件 Prefab。")]
		[SerializeField]
		private SimplePooledGameObjectMono _pooledPrefab;

		[Tooltip("物件的父母。")]
		[SerializeField]
		private Transform _poolParent;

		[Tooltip("在 Start() 時初始化。")]
		[SerializeField]
		private bool _initOnStart;

		[Tooltip("初始的物件數量。")]
		[SerializeField]
		private int _initAmount = 5;

		private readonly List<SimplePooledGameObjectMono> _idelPool = new List<SimplePooledGameObjectMono>();

		private readonly List<SimplePooledGameObjectMono> _activePool = new List<SimplePooledGameObjectMono>();

		private readonly List<SimplePooledGameObjectMono> _wholePool = new List<SimplePooledGameObjectMono>();

		public SimplePooledGameObjectMono PooledPrefab
		{
			get
			{
				return _pooledPrefab;
			}
			set
			{
				_pooledPrefab = value;
			}
		}

		public bool InitOnStart
		{
			get
			{
				return _initOnStart;
			}
			set
			{
				_initOnStart = value;
			}
		}

		public Transform PoolParent
		{
			get
			{
				return _poolParent;
			}
			set
			{
				_poolParent = value;
			}
		}

		public int InitAmount
		{
			get
			{
				return _initAmount;
			}
			set
			{
				_initAmount = value;
			}
		}

		public int IdlePoolAmount => _idelPool.Count;

		public int ActivePoolAmount => _activePool.Count;

		public int WholePoolAmount => _wholePool.Count;

		public event PoolChangedEventHandler OnInstantiateObj;

		private void Start()
		{
			if (InitOnStart)
			{
				Init(PooledPrefab, InitAmount);
			}
		}

		public void Init()
		{
			Init(PooledPrefab, InitAmount);
		}

		public void Init(SimplePooledGameObjectMono initPrefab, int initIndex)
		{
			if (PooledPrefab != initPrefab)
			{
				PooledPrefab = initPrefab;
			}
			for (int i = 0; i < initIndex; i++)
			{
				SimplePooledGameObjectMono simplePooledGameObjectMono = Object.Instantiate(initPrefab);
				simplePooledGameObjectMono.SetPoolSource(this);
				simplePooledGameObjectMono.Activate(active: false);
				simplePooledGameObjectMono.SetParent((_poolParent != null) ? _poolParent : transform, worldPositionStays: false);
				_idelPool.Add(simplePooledGameObjectMono);
				_wholePool.Add(simplePooledGameObjectMono);
			}
		}

		public SimplePooledGameObjectMono Get()
		{
			return Get(_poolParent);
		}

		public SimplePooledGameObjectMono Get(Transform parent, bool worldPositionStays = true)
		{
			bool flag = false;
			SimplePooledGameObjectMono simplePooledGameObjectMono;
			if (_idelPool.Count - 1 >= 0)
			{
				simplePooledGameObjectMono = _idelPool[0];
				_idelPool.RemoveAt(0);
			}
			else
			{
				simplePooledGameObjectMono = Object.Instantiate(PooledPrefab);
				flag = true;
			}
			_activePool.Add(simplePooledGameObjectMono);
			simplePooledGameObjectMono.SetPoolSource(this);
			simplePooledGameObjectMono.SetParent(parent, worldPositionStays);
			simplePooledGameObjectMono.Activate(active: true);
			if (!_wholePool.Contains(simplePooledGameObjectMono))
			{
				_wholePool.Add(simplePooledGameObjectMono);
			}
			if (flag)
			{
				OnInstantiateObj?.Invoke(simplePooledGameObjectMono);
			}
			return simplePooledGameObjectMono;
		}

		public void Recycle(SimplePooledGameObjectMono pooledObj)
		{
			Recycle(pooledObj, _poolParent, worldPositionStays: true, insertToFirst: false);
		}

		public void Recycle(SimplePooledGameObjectMono pooledObj, Transform parent, bool worldPositionStays, bool insertToFirst)
		{
			if (!_idelPool.Contains(pooledObj))
			{
				if (insertToFirst)
				{
					_idelPool.Insert(0, pooledObj);
				}
				else
				{
					_idelPool.Add(pooledObj);
				}
				_activePool.Remove(pooledObj);
				pooledObj.Activate(active: false);
				pooledObj.SetParent(parent, worldPositionStays);
			}
		}

		public void RecycleAllActive()
		{
			for (int num = _activePool.Count - 1; num >= 0; num--)
			{
				Recycle(_activePool[num]);
			}
		}

		public void RecycleAllActive(Transform parent, bool worldPositionStays, bool insertToFirst)
		{
			for (int num = _activePool.Count - 1; num >= 0; num--)
			{
				Recycle(_activePool[num], parent, worldPositionStays, insertToFirst);
			}
		}

		public SimplePooledGameObjectMono GetWholePool(int i)
		{
			return _wholePool[i];
		}

		public List<SimplePooledGameObjectMono> SortWholePool(IComparer<SimplePooledGameObjectMono> comparer)
		{
			_wholePool.Sort(comparer);
			List<SimplePooledGameObjectMono> list = new List<SimplePooledGameObjectMono>();
			for (int i = 0; i < _wholePool.Count; i++)
			{
				list.Add(_wholePool[i]);
			}
			return list;
		}

		public void SetSublingIndexByWholePool()
		{
			for (int i = 0; i < _wholePool.Count; i++)
			{
				_wholePool[i].transform.SetSiblingIndex(i);
			}
		}
	}
}
