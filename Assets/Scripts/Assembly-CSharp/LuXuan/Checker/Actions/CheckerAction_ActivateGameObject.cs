using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("GameObject/ActivateGameObject", 0)]
	public class CheckerAction_ActivateGameObject : ICheckerAction
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("要開啟 / 關閉的 GameObject。")]
			[SerializeField]
			private GameObject _gameObject;

			[Tooltip("當符合條件時，要開啟還是關閉。")]
			[SerializeField]
			private bool _meetConditionActivate = true;

			[Tooltip("當不符合條件時，要開啟還是關閉。")]
			[SerializeField]
			private bool _notMeetConditionActivate;

			public void SetActive(bool isMeetCondition)
			{
				if (isMeetCondition)
				{
					_gameObject.SetActive(_meetConditionActivate);
				}
				else
				{
					_gameObject.SetActive(_notMeetConditionActivate);
				}
			}
		}

		[Tooltip("物件開啟 / 關閉的設定。")]
		[SerializeField]
		private List<Settings> _settings = new List<Settings>();

		public void OnMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetActive(isMeetCondition: true);
			}
		}

		public void OnNotMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetActive(isMeetCondition: false);
			}
		}
	}
}
