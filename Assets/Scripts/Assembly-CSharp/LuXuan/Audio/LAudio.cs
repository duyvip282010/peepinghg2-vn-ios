using System;
using LuXuan.Audio.Unity;
using UnityEngine;

namespace LuXuan.Audio
{
	[Serializable]
	public class LAudio : IAudio, IDisposable
	{
		public LAudioField AudioField;

		[SerializeField]
		private GameObject _audioPoint;

		public bool IsInitialized { get; set; }

		public bool IsPlaying
		{
			get
			{
				if (CurrentAudio == null)
				{
					return false;
				}
				return CurrentAudio.IsPlaying;
			}
		}

		public GameObject AudioPoint
		{
			get
			{
				return _audioPoint;
			}
			set
			{
				_audioPoint = value;
				CurrentAudio.AudioPoint = _audioPoint;
			}
		}

		public UnityAudio CurrentAudio { get; private set; }

		public LAudio(LAudioField audioField)
		{
			TryCreateAudio(audioField, null);
			AudioField = audioField;
		}

		public LAudio(LAudioField audioField, GameObject audioPoint)
		{
			TryCreateAudio(audioField, audioPoint);
			AudioField = audioField;
			AudioPoint = audioPoint;
		}

		private void TryCreateAudio(LAudioField audioField, GameObject audioPoint)
		{
			if (!LAudioField.IsNull(audioField))
			{
				CurrentAudio = new UnityAudio();
			}
		}

		public void Initialize()
		{
			if (!IsInitialized)
			{
				if (CurrentAudio == null)
				{
					TryCreateAudio(AudioField, AudioPoint);
				}
				CurrentAudio?.Initialize();
				IsInitialized = true;
			}
		}

		public void Dispose()
		{
			CurrentAudio?.Dispose();
			IsInitialized = false;
		}

		public void Play(bool checkIfPlaying = true, bool releaseAfterStop = false)
		{
			CurrentAudio?.Play(checkIfPlaying, releaseAfterStop);
		}

		public void Stop(bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			CurrentAudio?.Stop(release, stopMode);
		}

		public void Pause()
		{
			CurrentAudio?.Pause();
		}

		public void Resume()
		{
			CurrentAudio?.Resume();
		}

		public void Release()
		{
			CurrentAudio?.Release();
		}

		public bool IsSameAudio(IAudio audio)
		{
			if (!(audio is LAudio lAudio))
			{
				return false;
			}
			return CurrentAudio?.IsSameAudio(lAudio.CurrentAudio) ?? false;
		}

		public IAudio ShallowCopy()
		{
			return MemberwiseClone() as IAudio;
		}

		public IAudio DeepCopy()
		{
			return new LAudio(AudioField, AudioPoint);
		}
	}
}
