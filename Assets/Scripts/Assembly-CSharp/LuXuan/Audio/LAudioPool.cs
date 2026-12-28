using System;
using LuXuan.Audio.Unity;
using UnityEngine;

namespace LuXuan.Audio
{
	[Serializable]
	public class LAudioPool : IAudio, IDisposable
	{
		public LAudioField AudioField;

		public int InitPoolCount = 3;

		[SerializeField]
		private GameObject _AudioPoint;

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
				return _AudioPoint;
			}
			set
			{
				_AudioPoint = value;
				CurrentAudio.AudioPoint = _AudioPoint;
			}
		}

		public UnityAudioPool CurrentAudio { get; private set; }

		public LAudioPool(LAudioField audioField, int initPoolCount)
		{
			TryCreateAudio(audioField, initPoolCount, null);
			AudioField = audioField;
			InitPoolCount = initPoolCount;
		}

		public LAudioPool(LAudioField audioField, int initPoolCount, GameObject audioPoint)
		{
			TryCreateAudio(audioField, initPoolCount, audioPoint);
			AudioField = audioField;
			InitPoolCount = initPoolCount;
			AudioPoint = audioPoint;
		}

		private bool TryCreateAudio(LAudioField audioField, int initPoolCount, GameObject audioPoint)
		{
			if (LAudioField.IsNull(audioField))
			{
				return false;
			}
			CurrentAudio = new UnityAudioPool();
			return true;
		}

		public void Initialize()
		{
			if (!IsInitialized)
			{
				if (CurrentAudio == null)
				{
					TryCreateAudio(AudioField, InitPoolCount, AudioPoint);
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
			if (!(audio is LAudioPool lAudioPool))
			{
				return false;
			}
			return CurrentAudio?.IsSameAudio(lAudioPool.CurrentAudio) ?? false;
		}

		public IAudio ShallowCopy()
		{
			return MemberwiseClone() as IAudio;
		}

		public IAudio DeepCopy()
		{
			return new LAudioPool(AudioField, InitPoolCount, AudioPoint);
		}
	}
}
