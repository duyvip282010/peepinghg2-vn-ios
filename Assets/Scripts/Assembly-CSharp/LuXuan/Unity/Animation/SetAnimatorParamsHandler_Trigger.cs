using System;
using UnityEngine;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	[AddTypeMenu("Trigger", 0)]
	public class SetAnimatorParamsHandler_Trigger : ISetAnimatorParamsHandler
	{
		[SerializeField]
		private string _paramName;

		public void SetParams(Animator animator)
		{
			animator.SetTrigger(_paramName);
		}
	}
}
