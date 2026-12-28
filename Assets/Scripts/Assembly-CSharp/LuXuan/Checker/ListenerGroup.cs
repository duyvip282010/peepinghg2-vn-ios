using System;
using UnityEngine;
using VContainer;

namespace LuXuan.Checker
{
	[Serializable]
	public class ListenerGroup
	{
		[Tooltip("設定要聽取的 listeners，根據此去決定何時檢查。")]
		[SerializeReference]
		[SubclassSelector]
		protected Listener[] _listeners;

		public void InjectListeners(IObjectResolver container)
		{
			for (int i = 0; i < _listeners.Length; i++)
			{
				container.Inject(_listeners[i]);
			}
		}

		public void RegisterEvents(Action callback)
		{
			for (int i = 0; i < _listeners.Length; i++)
			{
				_listeners[i].RegisterEvents(callback);
			}
		}

		public void UnregisterEvents(Action callback)
		{
			for (int i = 0; i < _listeners.Length; i++)
			{
				_listeners[i].UnregisterEvents(callback);
			}
		}
	}
}
