using UnityEngine;

namespace LuXuan.ObjectPool.Unity
{
	public class SimplePooledGameObjectMono_RecycleAfterAwhile : SimplePooledGameObjectMono
	{
		[Tooltip("在 OnEnable 多久後要被回收。")]
		[SerializeField]
		private float _recycleTime = 1f;

		[Tooltip("是否要忽略 Timescale。")]
		[SerializeField]
		private bool _unscaledTime;

		private float _recycleTimer;

		public float RecycleTime
		{
			get
			{
				return _recycleTime;
			}
			set
			{
				_recycleTime = value;
			}
		}

		public bool UnscaledTime
		{
			get
			{
				return _unscaledTime;
			}
			set
			{
				_unscaledTime = value;
			}
		}

		private void OnEnable()
		{
			_recycleTimer = _recycleTime;
		}

		private void Start()
		{
			StartCountdown(_recycleTime);
		}

		public void StartCountdown(float time)
		{
			_recycleTimer = time;
		}

		private void Update()
		{
			if (_recycleTimer > 0f)
			{
				_recycleTimer -= (_unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
				if (_recycleTimer <= 0f)
				{
					RecycleItselfBackToPool();
				}
			}
		}
	}
}
