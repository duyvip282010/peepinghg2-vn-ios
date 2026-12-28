using System;

namespace LuXuan.Checker
{
	[Serializable]
	public abstract class Listener
	{
		private Action _action;

		public virtual void RegisterEvents(Action callback)
		{
			_action = (Action)Delegate.Combine(_action, callback);
		}

		public virtual void UnregisterEvents(Action callback)
		{
			_action = (Action)Delegate.Remove(_action, callback);
		}

		protected virtual void InvokeEvent()
		{
			_action?.Invoke();
		}
	}
}
