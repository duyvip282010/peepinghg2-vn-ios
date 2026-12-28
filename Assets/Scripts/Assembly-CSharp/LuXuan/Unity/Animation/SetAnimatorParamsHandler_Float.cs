using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	[AddTypeMenu("Float", 0)]
	public class SetAnimatorParamsHandler_Float : ISetAnimatorParamsHandler
	{
		[SerializeField]
		private string _paramName;

		[SerializeField]
		private float _value;

		public void SetParams(Animator animator)
		{
			animator.SetFloat(_paramName, _value);
		}
	}
}
