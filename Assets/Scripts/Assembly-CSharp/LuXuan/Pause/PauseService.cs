using System.Collections.Generic;

namespace LuXuan.Pause
{
	public class PauseService : IPauseService
	{
		private readonly List<IPauseListener> _listeners = new List<IPauseListener>();

		private readonly List<IPauseCondition> _conditions = new List<IPauseCondition>();

		private readonly Dictionary<PauseLayer, bool> _pauseLayers = new Dictionary<PauseLayer, bool>();

		public bool IsPaused { get; private set; }

		public void RegisterListener(IPauseListener listener, bool checkPauseStatus = true)
		{
			if (_listeners.Contains(listener))
			{
				return;
			}
			_listeners.Add(listener);
			if (checkPauseStatus)
			{
				PauseDetails details = new PauseDetails(isInitialCheck: true);
				if (IsPaused)
				{
					listener.OnPause(details);
				}
				else
				{
					listener.OnResume(details);
				}
			}
		}

		public void UnregisterListener(IPauseListener listener)
		{
			if (_listeners.Contains(listener))
			{
				_listeners.Remove(listener);
			}
		}

		public void RegisterCondition(IPauseCondition condition)
		{
			if (!_conditions.Contains(condition))
			{
				_conditions.Add(condition);
			}
		}

		public void UnregisterCondition(IPauseCondition condition)
		{
			if (_conditions.Contains(condition))
			{
				_conditions.Remove(condition);
			}
		}

		public void TogglePause(PauseLayer layer)
		{
			if (_pauseLayers.ContainsKey(layer) && _pauseLayers[layer])
			{
				Resume(layer);
			}
			else
			{
				Pause(layer);
			}
		}

		public bool Pause(PauseLayer layer)
		{
			if (!CanPause())
			{
				return false;
			}
			_pauseLayers[layer] = true;
			CheckPauseStatus();
			NotifyLayerPause(layer);
			return true;
		}

		public bool Pause(PauseLayer layer, IPauseCondition registerCondition)
		{
			if (!Pause(layer))
			{
				return false;
			}
			RegisterCondition(registerCondition);
			return true;
		}

		public void Resume(PauseLayer layer)
		{
			_pauseLayers[layer] = false;
			CheckPauseStatus();
			NotifyLayerResume(layer);
		}

		public void Resume(PauseLayer layer, IPauseCondition unregisterCondition)
		{
			Resume(layer);
			UnregisterCondition(unregisterCondition);
		}

		public bool CanPause()
		{
			foreach (IPauseCondition condition in _conditions)
			{
				if (!condition.CanPause())
				{
					return false;
				}
			}
			return true;
		}

		private void CheckPauseStatus()
		{
			IsPaused = _pauseLayers.ContainsValue(value: true);
			PauseDetails details = new PauseDetails(isInitialCheck: false);
			foreach (IPauseListener listener in _listeners)
			{
				if (IsPaused)
				{
					listener.OnPause(details);
				}
				else
				{
					listener.OnResume(details);
				}
			}
		}

		private void NotifyLayerPause(PauseLayer layer)
		{
			foreach (IPauseListener listener in _listeners)
			{
				listener.OnPauseLayer(layer);
			}
		}

		private void NotifyLayerResume(PauseLayer layer)
		{
			foreach (IPauseListener listener in _listeners)
			{
				listener.OnResumeLayer(layer);
			}
		}
	}
}
