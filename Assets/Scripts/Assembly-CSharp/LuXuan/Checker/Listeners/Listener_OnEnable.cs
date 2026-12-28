using System;

namespace LuXuan.Checker.Listeners
{
	[Serializable]
	[AddTypeMenu("Unity/OnEnable", 0)]
	public class Listener_OnEnable : Listener
	{
		public override void RegisterEvents(Action callback)
		{
			base.RegisterEvents(callback);
			InvokeEvent();
		}

		public override void UnregisterEvents(Action callback)
		{
			base.UnregisterEvents(callback);
		}
	}
}
