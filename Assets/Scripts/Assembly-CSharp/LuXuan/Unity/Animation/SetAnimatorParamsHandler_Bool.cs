using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	[AddTypeMenu("Bool", 0)]
	public class SetAnimatorParamsHandler_Bool : ISetAnimatorParamsHandler
	{
		[SerializeField]
		private string _paramName;

		[SerializeField]
		private bool _value;

		public void SetParams(Animator animator)
		{
			animator.SetBool(_paramName, _value);
		}
	}
}
