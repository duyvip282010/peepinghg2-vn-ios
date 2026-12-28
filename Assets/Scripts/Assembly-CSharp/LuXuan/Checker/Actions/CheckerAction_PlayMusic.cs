using System;
using LuXuan.Audio;
using UnityEngine;

namespace LuXuan.Checker.Actions
{
	[Serializable]
	[AddTypeMenu("Audio/PlayMusic", 0)]
	public class CheckerAction_PlayMusic : ICheckerAction
	{
		[Tooltip("符合條件時要播放的音樂，如果留空的話便不會執行。")]
		[SerializeField]
		private LAudio _meetCondition;

		[Tooltip("不符合條件時要播放的音樂，如果留空的話便不會執行。")]
		[SerializeField]
		private LAudio _notMeetCondition;

		public void OnMeetCondition()
		{
			if (_meetCondition != null)
			{
				PlayMusicAsnyc(_meetCondition);
			}
		}

		public void OnNotMeetCondition()
		{
			if (_notMeetCondition != null)
			{
				PlayMusicAsnyc(_notMeetCondition);
			}
		}

		private void PlayMusicAsnyc(LAudio music)
		{
		}
	}
}
