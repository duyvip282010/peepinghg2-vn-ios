using System;
using UnityEngine;

namespace LuXuan.Audio
{
	public interface IAudio : IDisposable
	{
		bool IsInitialized { get; set; }

		bool IsPlaying { get; }

		GameObject AudioPoint { get; set; }

		void Initialize();

		void Play(bool checkIfPlaying = true, bool releaseAfterStop = false);

		void Stop(bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut);

		void Pause();

		void Resume();

		void Release();

		bool IsSameAudio(IAudio audio);

		IAudio ShallowCopy();

		IAudio DeepCopy();
	}
}
