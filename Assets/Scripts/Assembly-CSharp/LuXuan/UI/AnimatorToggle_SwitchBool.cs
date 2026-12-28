using System;
using UnityEngine;

namespace LuXuan.UI
{
	public class AnimatorToggle_SwitchBool : LToggle
	{
		[Serializable]
		public class BoolSetter
		{
			[Tooltip("要切換參數的 Animator。")]
			[SerializeField]
			private Animator _animator;

			[Tooltip("要切換的 bool 參數。")]
			public string BoolName;

			public void SetBool(bool value)
			{
				_animator.SetBool(BoolName, value);
			}
		}

		[Tooltip("要控制的 Animator 及 Bool 參數。")]
		[SerializeField]
		private BoolSetter[] _boolSetters;

		public override void Switch(bool isOn, bool notifyEvent, bool playAudio = true, bool instantTransition = false)
		{
			base.Switch(isOn, notifyEvent, playAudio, instantTransition);
			for (int i = 0; i < _boolSetters.Length; i++)
			{
				_boolSetters[i].SetBool(isOn);
			}
		}
	}
}
