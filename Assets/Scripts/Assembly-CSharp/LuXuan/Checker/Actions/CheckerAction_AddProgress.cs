using System;
using System.Collections.Generic;
using LuXuan.SaveSystem;
using UnityEngine;
using VContainer;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("Progress/AddProgress", 0)]
	public class CheckerAction_AddProgress : ICheckerAction
	{
		[Serializable]
		public class Settings
		{
			[SerializeField]
			private string _id = "";

			[SerializeField]
			private ProgressData _data;

			public void AddProgress(IProgressSave progressSave)
			{
				progressSave.AddProgress(_id, _data);
			}
		}

		[Tooltip("當符合條件時，要新增的進度。")]
		[SerializeField]
		private List<Settings> _meetConditionSettings = new List<Settings>();

		[Tooltip("當不符合條件時，要新增的進度。")]
		[SerializeField]
		private List<Settings> _notMeetConditionSettings = new List<Settings>();

		[Inject]
		private IProgressSave _progressSave;

		public void OnMeetCondition()
		{
			for (int i = 0; i < _meetConditionSettings.Count; i++)
			{
				_meetConditionSettings[i].AddProgress(_progressSave);
			}
		}

		public void OnNotMeetCondition()
		{
			for (int i = 0; i < _notMeetConditionSettings.Count; i++)
			{
				_notMeetConditionSettings[i].AddProgress(_progressSave);
			}
		}
	}
}
