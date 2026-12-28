using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public class AnimatorParamsInitializer : MonoBehaviour
	{
		[Serializable]
		public class ParamsSettings
		{
			[Tooltip("要設置的參數名稱。")]
			[SerializeField]
			private string _paramName = "";

			[Tooltip("如果該參數是 Float 的話，要設置的 float 值為何。")]
			public float FloatValue;

			[Tooltip("如果該參數是 Int 的話，要設置的 int 值為何。")]
			public int IntValue;

			[Tooltip("如果該參數是 Bool 的話，要設置的 bool 值為何。")]
			public bool BoolValue;

			[Tooltip("如果該參數是 Trigger 的話，是否要觸發 Trigger。")]
			public bool TriggerValue;

			public void SetValue(ref Animator animator)
			{
				bool flag = false;
				AnimatorControllerParameter[] parameters = animator.parameters;
				foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
				{
					if (!(animatorControllerParameter.name == _paramName))
					{
						continue;
					}
					flag = true;
					switch (animatorControllerParameter.type)
					{
					case AnimatorControllerParameterType.Float:
						animator.SetFloat(_paramName, FloatValue);
						break;
					case AnimatorControllerParameterType.Int:
						animator.SetInteger(_paramName, IntValue);
						break;
					case AnimatorControllerParameterType.Bool:
						animator.SetBool(_paramName, BoolValue);
						break;
					case AnimatorControllerParameterType.Trigger:
						if (TriggerValue)
						{
							animator.SetTrigger(_paramName);
						}
						break;
					}
				}
				if (!flag)
				{
					PPLog.Warning($"[AnimatorParamsInitializer] 該 Animator 並沒有要初始化的參數[{_paramName}]", animator.gameObject);
				}
			}
		}

		[Tooltip("在 Awake 時初始化。")]
		public bool InitOnAwake = true;

		[Tooltip("在 Start 時初始化。")]
		public bool InitOnStart;

		[Tooltip("在 OnEnable 時初始化。")]
		public bool InitOnEnable;

		[Tooltip("要設置的 Animator。")]
		[SerializeField]
		private Animator _animator;

		[Tooltip("要設置的參數們。")]
		[SerializeField]
		private ParamsSettings[] _paramsSettings = new ParamsSettings[0];

		private void Awake()
		{
			if (InitOnAwake)
			{
				SetAnimatorParameters();
			}
		}

		private void Start()
		{
			if (InitOnStart)
			{
				SetAnimatorParameters();
			}
		}

		private void OnEnable()
		{
			if (InitOnEnable)
			{
				SetAnimatorParameters();
			}
		}

		public void SetAnimatorParameters()
		{
			for (int i = 0; i < _paramsSettings.Length; i++)
			{
				_paramsSettings[i].SetValue(ref _animator);
			}
		}
	}
}
