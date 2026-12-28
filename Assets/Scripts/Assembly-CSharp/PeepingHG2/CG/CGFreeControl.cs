using System;

namespace PeepingHG2.CG
{
	public class CGFreeControl
	{
		public bool IsFreeControl { get; private set; }

		public event Action OnFreeControlStart;

		public event Action OnFreeControlStop;

		public void StartFreeControl()
		{
			IsFreeControl = true;
			OnFreeControlStart?.Invoke();
		}

		public void StopFreeControl()
		{
			IsFreeControl = false;
			OnFreeControlStop?.Invoke();
		}
	}
}
