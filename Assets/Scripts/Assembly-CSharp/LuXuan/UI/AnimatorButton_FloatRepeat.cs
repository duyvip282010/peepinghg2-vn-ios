using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public class AnimatorButton_FloatRepeat : LButton
	{
		[Serializable]
		public class FloatSetter
		{
			[SerializeField]
			private Animator _animator;

			[SerializeField]
			private string _floatName;

			[SerializeField]
			private float _defaultValue;

			[Tooltip("float 參數的最小值，當小於此值時便會重新從 Max 開始循環。")]
			[SerializeField]
			private float _minValue;

			[Tooltip("float 參數的最大值，當大於此值時便會重新從 Min 開始循環。")]
			[SerializeField]
			private float _maxValue = 5f;

			[Tooltip("float 參數每次切換要增加的值。")]
			[SerializeField]
			private float _switchValue = 1f;

			public string FloatName => _floatName;

			public float DefaultValue
			{
				get
				{
					return _defaultValue;
				}
				set
				{
					_defaultValue = value;
				}
			}

			public float MinValue
			{
				get
				{
					return _minValue;
				}
				set
				{
					_minValue = value;
				}
			}

			public float MaxValue
			{
				get
				{
					return _maxValue;
				}
				set
				{
					_maxValue = value;
				}
			}

			public float SwitchValue
			{
				get
				{
					return _switchValue;
				}
				set
				{
					_switchValue = value;
				}
			}

			public float CurrentValue { get; private set; }

			public void Init()
			{
				_animator.SetFloat(_floatName, _defaultValue);
			}

			public void Next()
			{
				CurrentValue += _switchValue;
				if (CurrentValue > _maxValue)
				{
					CurrentValue = _minValue;
				}
				else if (CurrentValue < _minValue)
				{
					CurrentValue = _maxValue;
				}
				_animator.SetFloat(_floatName, CurrentValue);
			}
		}

		[Tooltip("要控制的 Animator 及 Float 參數。")]
		[SerializeField]
		private List<FloatSetter> _floatSetters = new List<FloatSetter>();

		protected override void AwakeIfApplicationPlaying()
		{
			for (int i = 0; i < _floatSetters.Count; i++)
			{
				_floatSetters[i].Init();
			}
		}

		public override void Press(bool notifyEvent, bool playAudio = true)
		{
			base.Press(notifyEvent, playAudio);
			for (int i = 0; i < _floatSetters.Count; i++)
			{
				_floatSetters[i].Next();
			}
		}

		public float FindAnimatorCurrentValueByFloatName(string floatName)
		{
			FloatSetter floatSetter = _floatSetters.Find((FloatSetter x) => x.FloatName == floatName);
			if (floatSetter == null)
			{
				throw new Exception("[LButton_Animator_FloatRepeat.FindValueByFloatName] 找不到名稱為 " + floatName + " 的 FloatSetter。");
			}
			return floatSetter.CurrentValue;
		}
	}
}
