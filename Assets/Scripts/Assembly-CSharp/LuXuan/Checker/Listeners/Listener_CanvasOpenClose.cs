using System;
using LuXuan.UI;
using UnityEngine;

namespace LuXuan.Checker.Listeners
{
	[Serializable]
	[AddTypeMenu("UI/CanvasOpenClose", 0)]
	public class Listener_CanvasOpenClose : Listener
	{
		public enum Timing
		{
			BeforeOpened = 0,
			AfterOpened = 1,
			BeforeClosed = 2,
			AfterClosed = 3
		}

		[Tooltip("要聽取哪個 CanvasOpenClose 組件的事件。")]
		[SerializeField]
		private CanvasOpenClose _canvasOpenClose;

		[Tooltip("要聽取哪個時機觸發的事件。")]
		[SerializeField]
		private Timing _timing = Timing.AfterClosed;

		public override void RegisterEvents(Action callback)
		{
			base.RegisterEvents(callback);
			switch (_timing)
			{
			case Timing.BeforeOpened:
				_canvasOpenClose.BeforeOpened += OpenClose;
				break;
			case Timing.AfterOpened:
				_canvasOpenClose.AfterOpened += OpenClose;
				break;
			case Timing.BeforeClosed:
				_canvasOpenClose.BeforeClosed += OpenClose;
				break;
			case Timing.AfterClosed:
				_canvasOpenClose.AfterClosed += OpenClose;
				break;
			}
		}

		public override void UnregisterEvents(Action callback)
		{
			base.UnregisterEvents(callback);
			switch (_timing)
			{
			case Timing.BeforeOpened:
				_canvasOpenClose.BeforeOpened -= OpenClose;
				break;
			case Timing.AfterOpened:
				_canvasOpenClose.AfterOpened -= OpenClose;
				break;
			case Timing.BeforeClosed:
				_canvasOpenClose.BeforeClosed -= OpenClose;
				break;
			case Timing.AfterClosed:
				_canvasOpenClose.AfterClosed -= OpenClose;
				break;
			}
		}

		private void OpenClose()
		{
			InvokeEvent();
		}
	}
}
