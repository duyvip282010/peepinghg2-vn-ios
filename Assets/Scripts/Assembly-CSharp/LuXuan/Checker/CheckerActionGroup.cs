using System;
using UnityEngine;
using VContainer;

namespace LuXuan.Checker
{
	[Serializable]
	public class CheckerActionGroup
	{
		[Tooltip("檢查器行為，根據檢查條件後的結果來決定要如何執行行為。")]
		[SerializeReference]
		[SubclassSelector]
		protected ICheckerAction[] _actions;

		public void InjectActions(IObjectResolver container)
		{
			for (int i = 0; i < _actions.Length; i++)
			{
				container.Inject(_actions[i]);
			}
		}

		public void OnMeetCondition()
		{
			for (int i = 0; i < _actions.Length; i++)
			{
				_actions[i].OnMeetCondition();
			}
		}

		public void OnNotMeetCondition()
		{
			for (int i = 0; i < _actions.Length; i++)
			{
				_actions[i].OnNotMeetCondition();
			}
		}
	}
}
