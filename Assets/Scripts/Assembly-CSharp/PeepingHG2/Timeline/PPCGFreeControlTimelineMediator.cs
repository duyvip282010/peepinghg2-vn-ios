using System;
using PeepingHG2.CG;

namespace PeepingHG2.Timeline
{
	public class PPCGFreeControlTimelineMediator : ICGFreeControlTimelineMediator
	{
		private CGFreeControl _cgFreeControl;

		public bool IsFreeControl => _cgFreeControl.IsFreeControl;

		public event Action OnFreeControlStart
		{
			add
			{
				_cgFreeControl.OnFreeControlStart += value;
			}
			remove
			{
				_cgFreeControl.OnFreeControlStart -= value;
			}
		}

		public event Action OnFreeControlStop
		{
			add
			{
				_cgFreeControl.OnFreeControlStop += value;
			}
			remove
			{
				_cgFreeControl.OnFreeControlStop -= value;
			}
		}

		public void SetCGFreeControl(CGFreeControl cgFreeControl)
		{
			_cgFreeControl = cgFreeControl;
		}

		public void StartFreeControl()
		{
			_cgFreeControl.StartFreeControl();
		}

		public void StopFreeControl()
		{
			_cgFreeControl.StopFreeControl();
		}
	}
}
