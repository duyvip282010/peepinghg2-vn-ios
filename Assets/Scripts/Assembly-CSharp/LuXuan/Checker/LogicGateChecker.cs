using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker
{
	[Serializable]
	public class LogicGateChecker
	{
		[Tooltip("是否要在檢查條件為空的時候判斷為 true，如果有設置條件則會照舊檢查。")]
		public bool workWithEmpty;

		[Tooltip("檢查方式。")]
		public CheckingType checkingType;

		[Tooltip("是否要逆轉判斷的結果？")]
		public bool NOT;

		public bool Check(List<bool> conditions)
		{
			return CheckList(conditions, checkingType, NOT, workWithEmpty);
		}

		public static bool CheckList(List<bool> boolList, CheckingType gateOperation, bool applyNOTGate, bool workWithEmpty)
		{
			if (boolList == null)
			{
				return false;
			}
			if (boolList.Count == 0)
			{
				return workWithEmpty;
			}
			bool flag = gateOperation switch
			{
				CheckingType.AND => AndOperation(boolList), 
				CheckingType.OR => OrOperation(boolList), 
				_ => throw new ArgumentException("[LogicGateChecker] 無效的邏輯閘。"), 
			};
			if (applyNOTGate)
			{
				flag = !flag;
			}
			return flag;
		}

		private static bool AndOperation(List<bool> boolList)
		{
			bool flag = true;
			for (int i = 0; i < boolList.Count; i++)
			{
				flag &= boolList[i];
			}
			return flag;
		}

		private static bool OrOperation(List<bool> boolList)
		{
			bool flag = false;
			for (int i = 0; i < boolList.Count; i++)
			{
				flag |= boolList[i];
			}
			return flag;
		}

		private static bool XorOperation(List<bool> boolList)
		{
			bool flag = false;
			for (int i = 0; i < boolList.Count; i++)
			{
				flag ^= boolList[i];
			}
			return flag;
		}
	}
}
