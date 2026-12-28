using System;
using System.Collections.Generic;
using LuXuan.Math;
using UnityEngine;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public class AnimatorScrollbar_SetFloat : Scrollbar
	{
		[Serializable]
		public class FloatSetter
		{
			[Tooltip("要控制參數的 Animator。")]
			[SerializeField]
			private Animator _animator;

			[Tooltip("要控制的 float 參數名稱。")]
			[SerializeField]
			private string _floatName;

			[Tooltip("float 參數的最小值。")]
			[SerializeField]
			private float _minValue = 1f;

			[Tooltip("float 參數的最大值。")]
			[SerializeField]
			private float _maxValue = 2f;

			public string FloatName => _floatName;

			public void SetFloat(float value)
			{
				_animator.SetFloat(_floatName, MathHelper.Remap(value, 0f, 1f, _minValue, _maxValue));
			}

			public float ConvertToBarValue(float value)
			{
				return MathHelper.Remap(value, _minValue, _maxValue, 0f, 1f);
			}
		}

		[Tooltip("要控制的 Animator 及 Float 參數。")]
		[SerializeField]
		private List<FloatSetter> _floatSetters = new List<FloatSetter>();

		protected override void OnEnable()
		{
			base.OnEnable();
			if (Application.isPlaying)
			{
				onValueChanged.AddListener(SetAnimatorValue);
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (Application.isPlaying)
			{
				onValueChanged.RemoveListener(SetAnimatorValue);
			}
		}

		public virtual void SetAnimatorValue(float value)
		{
			for (int i = 0; i < _floatSetters.Count; i++)
			{
				_floatSetters[i].SetFloat(value);
			}
		}

		public virtual void SetBarValueWithAnimatorParamName(string paramName, float value)
		{
			FloatSetter floatSetter = _floatSetters.Find((FloatSetter s) => s.FloatName == paramName);
			if (floatSetter != null)
			{
				base.value = floatSetter.ConvertToBarValue(value);
			}
		}
	}
}
