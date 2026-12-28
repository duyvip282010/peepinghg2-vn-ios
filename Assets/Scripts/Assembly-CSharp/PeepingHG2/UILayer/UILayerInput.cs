using System;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2.UILayer
{
	public class UILayerInput : IUILayerInput
	{
		private readonly InputActionMap _inputActionMap_UI;

		private readonly InputActionMap _inputActionMap_Gameplay;

		private readonly InputAction _cancelAction;

		private Action<InputAction.CallbackContext> _action;

		public EventSystem EventSystem => EventSystem.current;

		public bool IsUsingUIMap { get; private set; }

		public UILayerInput()
		{
			_inputActionMap_UI = InputSystem.actions.FindActionMap("Menu");
			_inputActionMap_Gameplay = InputSystem.actions.FindActionMap("Gameplay");
			_cancelAction = _inputActionMap_UI.FindAction("Close");
			SwitchToUIInputMap(value: false);
		}

		public void SwitchToUIInputMap(bool value)
		{
			if (value)
			{
				_inputActionMap_UI.Enable();
				_inputActionMap_Gameplay.Disable();
			}
			else
			{
				_inputActionMap_UI.Disable();
				_inputActionMap_Gameplay.Enable();
			}
			if (EventSystem != null)
			{
				EventSystem.sendNavigationEvents = value;
			}
			IsUsingUIMap = value;
		}

		public void SetOnCancelAction(Action action)
		{
			_action = (InputAction.CallbackContext _) =>
			{
				action();
			};
			_cancelAction.performed += _action;
		}

		public void ResetOnCancelAction()
		{
			_cancelAction.performed -= _action;
			_action = null;
		}

		public void FocusUI(GameObject target)
		{
			if (!(EventSystem == null))
			{
				EventSystem.SetSelectedGameObject(target);
			}
		}
	}
}
