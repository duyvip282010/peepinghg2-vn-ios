using System;
using System.Collections.Generic;

namespace LuXuan.UI
{
	public sealed class UILayerManager : IUILayerManager, IDisposable
	{
		public class UILayerPriorityComparer : IComparer<IUILayer>
		{
			public int Compare(IUILayer x, IUILayer y)
			{
				if (x == null && y == null)
				{
					return 0;
				}
				if (x == null)
				{
					return 1;
				}
				return y?.Priority.CompareTo(x.Priority) ?? (-1);
			}
		}

		private readonly IUILayerInput _input;

		private readonly List<IUILayer> _uILayers = new List<IUILayer>();

		private readonly List<IUILayer> _interactableUILayers = new List<IUILayer>();

		private readonly UILayerPriorityComparer _uILayerPriorityComparer = new UILayerPriorityComparer();

		public int InteractableUIPriority
		{
			get
			{
				int result = -1;
				if (_interactableUILayers.Count > 0)
				{
					return _interactableUILayers[0].Priority;
				}
				return result;
			}
		}

		public UILayerManager(IUILayerInput input)
		{
			_input = input;
			_input.SetOnCancelAction(OnInputCancel);
		}

		public void Dispose()
		{
			_input.ResetOnCancelAction();
		}

		public void RegisterUILayer(params IUILayer[] targets)
		{
			bool flag = false;
			foreach (IUILayer item in targets)
			{
				if (!_uILayers.Contains(item))
				{
					_uILayers.Add(item);
					flag = true;
				}
			}
			if (flag)
			{
				Refresh();
			}
		}

		public void UnregisterUILayer(params IUILayer[] targets)
		{
			bool flag = false;
			foreach (IUILayer iUILayer in targets)
			{
				if (_uILayers.Contains(iUILayer))
				{
					iUILayer.SetInteractable(interactable: false);
					_uILayers.Remove(iUILayer);
					flag = true;
				}
			}
			if (flag)
			{
				Refresh();
			}
		}

		public void Refresh()
		{
			if (_uILayers.Count > 0)
			{
				_uILayers.Sort(_uILayerPriorityComparer);
				_interactableUILayers.Clear();
				IUILayer iUILayer = _uILayers[0];
				foreach (IUILayer uILayer in _uILayers)
				{
					if (uILayer.Priority == iUILayer.Priority)
					{
						uILayer.SetInteractable(interactable: true);
						_interactableUILayers.Add(uILayer);
					}
					else
					{
						uILayer.SetInteractable(interactable: false);
					}
				}
			}
			else
			{
				_interactableUILayers.Clear();
			}
			FocusCurrentInteractableUILayers();
			CheckInputMap();
		}

		private void FocusCurrentInteractableUILayers()
		{
			foreach (IUILayer interactableUILayer in _interactableUILayers)
			{
				if (interactableUILayer.FirstFocusWhenInteractable != null)
				{
					_input.FocusUI(interactableUILayer.FirstFocusWhenInteractable);
				}
			}
		}

		private void CheckInputMap()
		{
			bool value = false;
			for (int i = 0; i < _interactableUILayers.Count; i++)
			{
				if (_interactableUILayers[i].ApplyUIInputMap)
				{
					value = true;
					break;
				}
			}
			_input.SwitchToUIInputMap(value);
		}

		private void OnInputCancel()
		{
			if (_interactableUILayers.Count > 0)
			{
				List<IUILayer> interactableUILayers = _interactableUILayers;
				IUILayer iUILayer = interactableUILayers[interactableUILayers.Count - 1];
				if (iUILayer.IsInputCancelable)
				{
					iUILayer.OnCancel();
				}
			}
		}

		public override string ToString()
		{
			string text = "[UILayerManager]\nCurrent UILayers: ";
			for (int i = 0; i < _uILayers.Count; i++)
			{
				text += $"{_uILayers[i].GetType().Name} (Priority: {_uILayers[i].Priority}), ";
			}
			text += "\nInteractable UILayers: ";
			for (int j = 0; j < _interactableUILayers.Count; j++)
			{
				text = text + _interactableUILayers[j].GetType().Name + ", ";
			}
			return text;
		}
	}
}
