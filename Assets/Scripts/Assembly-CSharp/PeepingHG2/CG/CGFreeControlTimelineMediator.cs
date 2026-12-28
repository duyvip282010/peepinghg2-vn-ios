using System;
using UnityEngine;
using VContainer;

namespace PeepingHG2.CG
{
	public class CGFreeControlTimelineMediator : MonoBehaviour, ICGFreeControlTimelineMediator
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

		[Inject]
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
