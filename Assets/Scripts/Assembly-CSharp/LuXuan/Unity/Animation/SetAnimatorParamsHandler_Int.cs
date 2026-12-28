using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	[AddTypeMenu("Int", 0)]
	public class SetAnimatorParamsHandler_Int : ISetAnimatorParamsHandler
	{
		[SerializeField]
		private string _paramName;

		[SerializeField]
		private int _value;

		public void SetParams(Animator animator)
		{
			animator.SetInteger(_paramName, _value);
		}
	}
}
