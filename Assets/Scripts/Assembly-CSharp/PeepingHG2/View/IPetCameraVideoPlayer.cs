using System;
using PeepingHG2.Model;

namespace PeepingHG2.View
{
	public interface IPetCameraVideoPlayer
	{
		float Duration { get; }

		float CurrentTime { get; }

		bool IsPlaying { get; }

		long CurrentFrame { get; }

		event Action<float> OnProgress;

		event Action OnPlayStateChanged;

		event Action OnCompleted;

		void Load(PPPetCameraVideoSource source);

		void Play();

		void Pause();

		void Seek(float seconds);

		void Stop();
	}
}
