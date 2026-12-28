using System;

namespace LuXuan.UI
{
	public interface IUILayerManager : IDisposable
	{
		int InteractableUIPriority { get; }

		void RegisterUILayer(params IUILayer[] targets);

		void UnregisterUILayer(params IUILayer[] targets);

		void Refresh();
	}
}
