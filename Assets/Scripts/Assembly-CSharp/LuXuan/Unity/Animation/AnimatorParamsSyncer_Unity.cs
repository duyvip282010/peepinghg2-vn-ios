using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorParamsSyncer_Unity : AnimatorParamsSyncer
	{
		[Serializable]
		public class Syncer
		{
			public AnimatorControllerParameterType ParamType;

			public string Name;

			private bool _lastBoolValue;

			private float _lastFloatValue;

			private int _lastIntValue;

			internal event Action<string, bool> OnBoolChanged;

			internal event Action<string, float> OnFloatChanged;

			internal event Action<string, int> OnIntChanged;

			public void Sync(Animator animator)
			{
				switch (ParamType)
				{
				case AnimatorControllerParameterType.Bool:
				{
					bool flag = animator.GetBool(Name);
					if (flag != _lastBoolValue)
					{
						_lastBoolValue = flag;
						OnBoolChanged?.Invoke(Name, flag);
					}
					break;
				}
				case AnimatorControllerParameterType.Float:
				{
					float num = animator.GetFloat(Name);
					if (!Mathf.Approximately(num, _lastFloatValue))
					{
						_lastFloatValue = num;
						OnFloatChanged?.Invoke(Name, num);
					}
					break;
				}
				case AnimatorControllerParameterType.Int:
				{
					int integer = animator.GetInteger(Name);
					if (integer != _lastIntValue)
					{
						_lastIntValue = integer;
						OnIntChanged?.Invoke(Name, integer);
					}
					break;
				}
				case AnimatorControllerParameterType.Trigger:
					throw new NotSupportedException("[AnimatorParamsSyncer_Unity.Sync] 不支援 Trigger 參數。");
				}
			}
		}

		[SerializeField]
		private Syncer[] _syncers;

		private Animator _animator;

		public override event Action<string, bool> OnBoolChanged
		{
			add
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnBoolChanged += value;
				}
			}
			remove
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnBoolChanged -= value;
				}
			}
		}

		public override event Action<string, float> OnFloatChanged
		{
			add
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnFloatChanged += value;
				}
			}
			remove
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnFloatChanged -= value;
				}
			}
		}

		public override event Action<string, int> OnIntChanged
		{
			add
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnIntChanged += value;
				}
			}
			remove
			{
				Syncer[] syncers = _syncers;
				for (int i = 0; i < syncers.Length; i++)
				{
					syncers[i].OnIntChanged -= value;
				}
			}
		}

		private void Awake()
		{
			_animator = GetComponent<Animator>();
		}

		public override void SyncParams()
		{
			Syncer[] syncers = _syncers;
			for (int i = 0; i < syncers.Length; i++)
			{
				syncers[i].Sync(_animator);
			}
		}
	}
}
