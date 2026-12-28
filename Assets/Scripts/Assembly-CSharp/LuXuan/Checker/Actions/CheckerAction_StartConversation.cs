using System;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("Dialogue/StartConversation", 0)]
	public class CheckerAction_StartConversation : ICheckerAction
	{
		[Tooltip("符合條件時要執行的對話，如果留空的話便不會執行。")]
		[SerializeField]
		private string _meetCondition;

		[Tooltip("不符合條件時要執行的對話，如果留空的話便不會執行。")]
		[SerializeField]
		private string _notMeetCondition;

		public void OnMeetCondition()
		{
			string.IsNullOrEmpty(_meetCondition);
		}

		public void OnNotMeetCondition()
		{
			string.IsNullOrEmpty(_notMeetCondition);
		}
	}
}
