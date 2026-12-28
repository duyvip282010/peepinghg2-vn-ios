using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.InteractSystem
{
	[Serializable]
	public class LogicGateChecker
	{
		[Tooltip("是否要在檢查條件為空的時候判斷為 true，如果有設置條件則會照舊檢查。")]
		public bool WorkWithEmpty;

		[Tooltip("檢查方式。")]
		public CheckingType CheckingType;

		[Tooltip("是否要逆轉判斷的結果？")]
		public bool NOT;

		public bool Check(List<bool> conditions)
		{
			return Check(conditions.ToArray(), CheckingType, NOT, WorkWithEmpty);
		}

		public bool Check(params bool[] conditions)
		{
			return Check(conditions, CheckingType, NOT, WorkWithEmpty);
		}

		public static bool Check(bool[] conditions, CheckingType gateOperation, bool applyNOTGate, bool workWithEmpty)
		{
			if (conditions == null)
			{
				return false;
			}
			if (conditions.Length == 0)
			{
				return workWithEmpty;
			}
			bool flag = gateOperation switch
			{
				CheckingType.AND => AndOperation(conditions), 
				CheckingType.OR => OrOperation(conditions), 
				_ => throw new ArgumentException("[LogicGateChecker] 無效的邏輯閘。"), 
			};
			if (applyNOTGate)
			{
				flag = !flag;
			}
			return flag;
		}

		private static bool AndOperation(bool[] conditions)
		{
			bool flag = true;
			for (int i = 0; i < conditions.Length; i++)
			{
				flag &= conditions[i];
			}
			return flag;
		}

		private static bool OrOperation(bool[] conditions)
		{
			bool flag = false;
			for (int i = 0; i < conditions.Length; i++)
			{
				flag |= conditions[i];
			}
			return flag;
		}

		private static bool XorOperation(bool[] conditions)
		{
			bool flag = false;
			for (int i = 0; i < conditions.Length; i++)
			{
				flag ^= conditions[i];
			}
			return flag;
		}
	}
}
