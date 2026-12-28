using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("Behaviour/EnableBehaviour", 0)]
	public class CheckerAction_EnableBehaviour : ICheckerAction
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("要啟用 / 停用的 Behaviour。")]
			[SerializeField]
			private Behaviour _behaviour;

			[Tooltip("當符合條件時，要啟用還是停用。")]
			[SerializeField]
			private bool _meetConditionEnable = true;

			[Tooltip("當不符合條件時，要啟用還是停用。")]
			[SerializeField]
			private bool _notMeetConditionEnable;

			public void SetEnable(bool isMeetCondition)
			{
				if (isMeetCondition)
				{
					_behaviour.enabled = _meetConditionEnable;
				}
				else
				{
					_behaviour.enabled = _notMeetConditionEnable;
				}
			}
		}

		[Tooltip("Behaviour 啟用 / 停用的設定。")]
		[SerializeField]
		private List<Settings> _settings = new List<Settings>();

		public void OnMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetEnable(isMeetCondition: true);
			}
		}

		public void OnNotMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetEnable(isMeetCondition: false);
			}
		}
	}
}
