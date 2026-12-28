using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Conditions
{
	[Serializable]
	[AddTypeMenu("UniversalChecker/CheckUniversalChecker", 0)]
	public class CheckerCondition_CheckUniversalChecker : ICheckerCondition
	{
		[Tooltip("邏輯閘檢查器。")]
		[SerializeField]
		private LogicGateChecker _logicGate = new LogicGateChecker();

		[Tooltip("要檢查的 UniversalChecker_Mono。")]
		[SerializeField]
		private List<UniversalChecker_Mono> _monoCheckers = new List<UniversalChecker_Mono>();

		[Tooltip("要檢查的 UniversalChecker_ScriptableObj。")]
		[SerializeField]
		private List<UniversalChecker_ScriptableObj> _scriptableObjCheckers = new List<UniversalChecker_ScriptableObj>();

		private readonly List<bool> _conditions = new List<bool>();

		public bool Check()
		{
			_conditions.Clear();
			for (int i = 0; i < _monoCheckers.Count; i++)
			{
				_conditions.Add(_monoCheckers[i].Check());
			}
			for (int j = 0; j < _scriptableObjCheckers.Count; j++)
			{
				_conditions.Add(_scriptableObjCheckers[j].Check());
			}
			return _logicGate.Check(_conditions);
		}
	}
}
