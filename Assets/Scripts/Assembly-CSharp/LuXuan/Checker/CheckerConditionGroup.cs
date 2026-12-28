using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace LuXuan.Checker
{
	[Serializable]
	public class CheckerConditionGroup
	{
		[Tooltip("用於要如何檢查條件的邏輯閘檢查器。")]
		[SerializeField]
		private LogicGateChecker _conditionLogicGate;

		[Tooltip("檢查器條件，會檢查完條件後，再通知所有 actions 要如何執行。")]
		[SerializeReference]
		[SubclassSelector]
		private ICheckerCondition[] _conditions;

		private readonly List<bool> _conditionResults = new List<bool>();

		public void InjectConditions(IObjectResolver container)
		{
			for (int i = 0; i < _conditions.Length; i++)
			{
				container.Inject(_conditions[i]);
			}
		}

		public bool Check()
		{
			_conditionResults.Clear();
			for (int i = 0; i < _conditions.Length; i++)
			{
				_conditionResults.Add(_conditions[i].Check());
			}
			return _conditionLogicGate.Check(_conditionResults);
		}
	}
}
