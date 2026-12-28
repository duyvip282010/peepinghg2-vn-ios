using System;

namespace PeepingHG2.CG
{
	public class CGOneMoreTime
	{
		public bool IsWaitingOneMoreTime { get; private set; }

		public event Action OnWaitingOneMoreTime;

		public event Action OnOneMoreTime;

		public void StartWaitingOneMoreTime()
		{
			IsWaitingOneMoreTime = true;
			OnWaitingOneMoreTime?.Invoke();
		}

		public void OneMoreTime()
		{
			IsWaitingOneMoreTime = false;
			OnOneMoreTime?.Invoke();
		}
	}
}
