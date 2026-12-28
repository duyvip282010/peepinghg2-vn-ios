using System;
using System.Collections.Generic;
using LuXuan.SaveSystem;
using UnityEngine;
using VContainer;

namespace LuXuan.Checker.Conditions
{
	[Serializable]
	[AddTypeMenu("Progress/RequiredProgress", 0)]
	public class CheckerCondition_RequiredProgress : ICheckerCondition
	{
		[Serializable]
		public class Checker
		{
			[Serializable]
			public class ProgressInfo
			{
				[Tooltip("要檢查的 ID。")]
				[SerializeField]
				private string _key = "";

				[Tooltip("要如何比較檢查的資料。")]
				[SerializeField]
				private CompareMode _compareMode;

				[Tooltip("要檢查的存檔資料。")]
				[SerializeField]
				private ProgressData _data;

				public string Key => _key;

				public bool CompareData(ProgressData comparedData)
				{
					return _compareMode switch
					{
						CompareMode.Equal => _data == comparedData, 
						CompareMode.NotEqual => _data != comparedData, 
						CompareMode.Greater => _data > comparedData, 
						CompareMode.GreaterOrEqual => _data >= comparedData, 
						CompareMode.Less => _data < comparedData, 
						CompareMode.LessOrEqual => _data <= comparedData, 
						_ => false, 
					};
				}
			}

			[Tooltip("邏輯閘檢查器。")]
			[SerializeField]
			private LogicGateChecker _logicGate;

			[Tooltip("要檢查的存檔。")]
			[SerializeField]
			private List<ProgressInfo> _progress = new List<ProgressInfo>();

			private readonly List<bool> _conditionResults = new List<bool>();

			public bool Check(IProgressSave progressSave)
			{
				_conditionResults.Clear();
				foreach (ProgressInfo item in _progress)
				{
					ProgressData progress = progressSave.GetProgress(item.Key);
					_conditionResults.Add(progress != null && item.CompareData(progress));
				}
				return _logicGate.Check(_conditionResults);
			}
		}

		[Tooltip("需要這個檢查器的條件為 true 才會執行。")]
		[SerializeField]
		protected Checker _requiredChecker;

		[Tooltip("如果這個檢查器的條件為 true 則會阻擋執行，就算 requiredChecker 符合條件也不會執行。")]
		[SerializeField]
		protected Checker _blockedChecker;

		[Inject]
		private IProgressSave _progressSave;

		public bool Check()
		{
			if (_requiredChecker != null && !_requiredChecker.Check(_progressSave))
			{
				return false;
			}
			if (_blockedChecker != null && _blockedChecker.Check(_progressSave))
			{
				return false;
			}
			return true;
		}
	}
}
