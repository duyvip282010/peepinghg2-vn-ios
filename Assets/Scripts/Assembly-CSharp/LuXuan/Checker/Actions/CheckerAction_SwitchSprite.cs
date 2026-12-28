using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("SpriteRenderer/SwitchSprite", 0)]
	public class CheckerAction_SwitchSprite : ICheckerAction
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("要切換的 Renderer。")]
			[SerializeField]
			private SpriteRenderer _renderer;

			[Tooltip("當符合條件時，要切換的 Sprite。")]
			[SerializeField]
			private Sprite _meetConditionSprite;

			[Tooltip("當不符合條件時，要切換的 Sprite。")]
			[SerializeField]
			private Sprite _notMeetConditionSprite;

			public void SetSprite(bool isMeetCondition)
			{
				if (isMeetCondition)
				{
					_renderer.sprite = _meetConditionSprite;
				}
				else
				{
					_renderer.sprite = _notMeetConditionSprite;
				}
			}
		}

		[Tooltip("要切換 Sprite 的設定。")]
		[SerializeField]
		private List<Settings> _settings = new List<Settings>();

		public void OnMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetSprite(isMeetCondition: true);
			}
		}

		public void OnNotMeetCondition()
		{
			for (int i = 0; i < _settings.Count; i++)
			{
				_settings[i].SetSprite(isMeetCondition: false);
			}
		}
	}
}
