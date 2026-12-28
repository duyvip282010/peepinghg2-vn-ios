using System;

namespace PeepingHG2.CG
{
	public interface ICGFreeControlTimelineMediator
	{
		bool IsFreeControl { get; }

		event Action OnFreeControlStart;

		event Action OnFreeControlStop;

		void StartFreeControl();

		void StopFreeControl();
	}
}
