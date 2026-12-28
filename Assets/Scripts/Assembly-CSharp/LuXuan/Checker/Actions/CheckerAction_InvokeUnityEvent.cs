using System;
using UnityEngine;
using UnityEngine.Events;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("UnityEvent/InvokeUnityEvent", 0)]
	public class CheckerAction_InvokeUnityEvent : ICheckerAction
	{
		[Tooltip("符合條件時要執行的 UnityEvent。")]
		[SerializeField]
		private UnityEvent _meetCondition;

		[Tooltip("不符合條件時要執行的 UnityEvent。")]
		[SerializeField]
		private UnityEvent _notMeetCondition;

		public void OnMeetCondition()
		{
			_meetCondition.Invoke();
		}

		public void OnNotMeetCondition()
		{
			_notMeetCondition.Invoke();
		}
	}
}
