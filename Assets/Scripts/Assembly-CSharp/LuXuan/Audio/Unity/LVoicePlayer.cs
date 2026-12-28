using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	public class LVoicePlayer : MonoBehaviour
	{
		public delegate void PlayEventHandler(string audioID);

		public delegate void StopEventHandler();

		public delegate void PauseResumeEventHandler();

		[Tooltip("（選填）音訊的發聲點。")]
		public GameObject AudioPoint;

		[Tooltip("所有音訊的欄位。")]
		public LAudioFieldScriptableGroup FieldGroup;

		private Dictionary<string, LAudioField> _fieldDict;

		public IAudio CurrentAudio { get; private set; }

		public bool IsPlaying
		{
			get
			{
				if (CurrentAudio != null)
				{
					return CurrentAudio.IsPlaying;
				}
				return false;
			}
		}

		public event PlayEventHandler OnPlay;

		public event StopEventHandler OnStop;

		public event PauseResumeEventHandler OnPause;

		public event PauseResumeEventHandler OnResume;

		public void Initialize()
		{
			_fieldDict = FieldGroup.ToDictionary();
		}

		public void Dispose()
		{
			_fieldDict = null;
			if (CurrentAudio != null)
			{
				CurrentAudio.Dispose();
				CurrentAudio = null;
			}
		}

		public void Play(string audioID)
		{
			if (_fieldDict.TryGetValue(audioID, out var value))
			{
				Stop();
				if (AudioPoint != null)
				{
					CurrentAudio = new LAudio(value, AudioPoint);
				}
				else
				{
					CurrentAudio = new LAudio(value);
				}
				CurrentAudio.Initialize();
				CurrentAudio.Play(checkIfPlaying: true, releaseAfterStop: true);
				OnPlay?.Invoke(audioID);
			}
			else
			{
				PPLog.Warning("[LVoicePlayer.Player.Play] 找不到 ID 為 " + audioID + " 的音訊欄位。");
			}
		}

		public void Stop()
		{
			if (CurrentAudio != null)
			{
				CurrentAudio.Dispose();
				CurrentAudio = null;
				OnStop?.Invoke();
			}
		}

		public void Pause()
		{
			if (CurrentAudio != null)
			{
				CurrentAudio.Pause();
				OnPause?.Invoke();
			}
		}

		public void Resume()
		{
			if (CurrentAudio != null)
			{
				CurrentAudio.Resume();
				OnResume?.Invoke();
			}
		}
	}
}
