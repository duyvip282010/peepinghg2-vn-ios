using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("UniversalChecker/CheckUniversalChecker_ScriptableObj", 0)]
	public class CheckerAction_CheckUniversalChecker_ScriptableObj : ICheckerAction
	{
		[Tooltip("符合條件時要檢查的 UniversalChecker_ScriptableObj。")]
		[SerializeField]
		private List<UniversalChecker_ScriptableObj> _meetCondition = new List<UniversalChecker_ScriptableObj>();

		[Tooltip("不符合條件時要檢查的 UniversalChecker_ScriptableObj。")]
		[SerializeField]
		private List<UniversalChecker_ScriptableObj> _notMeetCondition = new List<UniversalChecker_ScriptableObj>();

		public void OnMeetCondition()
		{
			foreach (UniversalChecker_ScriptableObj item in _meetCondition)
			{
				item.Check();
			}
		}

		public void OnNotMeetCondition()
		{
			foreach (UniversalChecker_ScriptableObj item in _notMeetCondition)
			{
				item.Check();
			}
		}
	}
}
