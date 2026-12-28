using System;

namespace PeepingHG2.CG
{
	public interface ICGOneMoreTimeTimelineMediator
	{
		bool IsWaitingOneMoreTime { get; }

		event Action OnWaitingOneMoreTime;

		event Action OnOneMoreTime;

		void StartWaitingOneMoreTime();

		void OneMoreTime();
	}
}
