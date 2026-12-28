using System;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	[Serializable]
	public class UnityAudio : IAudio, IDisposable
	{
		public bool IsInitialized { get; set; }

		public bool IsPlaying
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public GameObject AudioPoint
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public void Initialize()
		{
			if (!IsInitialized)
			{
				IsInitialized = true;
			}
		}

		public void Dispose()
		{
		}

		public void Play(bool checkIfPlaying = true, bool releaseAfterStop = false)
		{
			throw new NotImplementedException();
		}

		public void Stop(bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			throw new NotImplementedException();
		}

		public void Pause()
		{
			throw new NotImplementedException();
		}

		public void Resume()
		{
			throw new NotImplementedException();
		}

		public void Release()
		{
			throw new NotImplementedException();
		}

		public bool IsSameAudio(IAudio audio)
		{
			throw new NotImplementedException();
		}

		public IAudio ShallowCopy()
		{
			return MemberwiseClone() as IAudio;
		}

		public IAudio DeepCopy()
		{
			return new UnityAudio();
		}
	}
}
