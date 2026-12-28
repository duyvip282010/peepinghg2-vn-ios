using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("UniversalChecker/CheckUniversalChecker_Mono", 0)]
	public class CheckerAction_CheckUniversalChecker_Mono : ICheckerAction
	{
		[Tooltip("符合條件時要檢查的 UniversalChecker_Mono。")]
		[SerializeField]
		private List<UniversalChecker_Mono> _meetCondition = new List<UniversalChecker_Mono>();

		[Tooltip("不符合條件時要檢查的 UniversalChecker_Mono。")]
		[SerializeField]
		private List<UniversalChecker_Mono> _notMeetCondition = new List<UniversalChecker_Mono>();

		public void OnMeetCondition()
		{
			foreach (UniversalChecker_Mono item in _meetCondition)
			{
				item.Check();
			}
		}

		public void OnNotMeetCondition()
		{
			foreach (UniversalChecker_Mono item in _notMeetCondition)
			{
				item.Check();
			}
		}
	}
}
