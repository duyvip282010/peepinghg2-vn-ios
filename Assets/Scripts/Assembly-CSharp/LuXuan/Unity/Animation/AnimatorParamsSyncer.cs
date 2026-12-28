using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public abstract class AnimatorParamsSyncer : MonoBehaviour, IAnimatorParamsSyncer
	{
		[SerializeField]
		private bool _manualUpdate;

		[SerializeField]
		private float _updateInterval = 0.2f;

		private float _updateIntervalTimer;

		public bool ManualUpdate
		{
			get
			{
				return _manualUpdate;
			}
			set
			{
				_manualUpdate = value;
			}
		}

		public float UpdateInterval
		{
			get
			{
				return _updateInterval;
			}
			set
			{
				_updateInterval = value;
			}
		}

		public abstract event Action<string, bool> OnBoolChanged;

		public abstract event Action<string, float> OnFloatChanged;

		public abstract event Action<string, int> OnIntChanged;

		protected virtual void Update()
		{
			if (!_manualUpdate)
			{
				_updateIntervalTimer += Time.deltaTime;
				if (!(_updateIntervalTimer < _updateInterval))
				{
					_updateIntervalTimer = 0f;
					SyncParams();
				}
			}
		}

		public abstract void SyncParams();
	}
}
