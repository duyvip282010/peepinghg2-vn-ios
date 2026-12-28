using System;
using LuXuan.Sequence.Unity;
using LuXuan.UI;
using LuXuan.Unity.Animation;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CgHUD_Main : LuXuan.UI.HUD
	{
		[SerializeField]
		private AnimatorParamsSyncer _cgAnimatorParamsSyncer;

		[SerializeField]
		private AnimatorScrollbar_SetFloat _sexSpeedScrollbar;

		[SerializeField]
		private LButton _stopFreeControlButton;

		private Action _stopFreeControlAction;

		[SerializeField]
		private LButton _orgasmButton;

		[SerializeField]
		private LButton _oneMoreTimeButton;

		[SerializeField]
		private LSequence_Mono[] _oneMoreTimeAddedSequences;

		private Action _oneMoreTimeAction;

		[SerializeField]
		private LButton[] _leaveCGButtons;

		private void Awake()
		{
			UpdateCgAnimatorParamsChangedHandler(register: true);
			SetInteractable_StopFreeControlButton(interactable: false);
			SetInteractable_OrgasmButton(interactable: false);
			SetInteractable_OneMoreTimeButton(interactable: false);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			UpdateCgAnimatorParamsChangedHandler(register: false);
		}

		public void OnFreeControlStart()
		{
			UpdateCgAnimatorParamsChangedHandler(register: false);
			SetInteractable_StopFreeControlButton(interactable: true);
			SetInteractable_OneMoreTimeButton(interactable: false);
		}

		public void OnFreeControlStop()
		{
			UpdateCgAnimatorParamsChangedHandler(register: true);
			SetInteractable_StopFreeControlButton(interactable: false);
		}

		public void OnWaitingOneMoreTime()
		{
			SetInteractable_OneMoreTimeButton(interactable: true);
			SetInteractable_OrgasmButton(interactable: false);
		}

		public void OnOneMoreTime()
		{
			SetInteractable_OneMoreTimeButton(interactable: false);
			SetInteractable_OrgasmButton(interactable: true);
		}

		private void UpdateCgAnimatorParamsChangedHandler(bool register)
		{
			if (register)
			{
				_cgAnimatorParamsSyncer.OnFloatChanged -= OnCgAnimatorParamChanged_Float;
				_cgAnimatorParamsSyncer.OnFloatChanged += OnCgAnimatorParamChanged_Float;
			}
			else
			{
				_cgAnimatorParamsSyncer.OnFloatChanged -= OnCgAnimatorParamChanged_Float;
			}
		}

		private void OnCgAnimatorParamChanged_Float(string name, float value)
		{
			_sexSpeedScrollbar.SetBarValueWithAnimatorParamName(name, value);
		}

		public void SetInteractable_StopFreeControlButton(bool interactable)
		{
			if (_stopFreeControlButton.interactable != interactable)
			{
				_stopFreeControlButton.interactable = interactable;
			}
		}

		public void SetAction_StopFreeControl(Action action)
		{
			_stopFreeControlAction = action;
			_stopFreeControlButton.OnClick += _stopFreeControlAction;
		}

		public void ResetAction_StopFreeControl()
		{
			if (_stopFreeControlAction != null)
			{
				_stopFreeControlButton.OnClick -= _stopFreeControlAction;
			}
		}

		public void SetInteractable_OrgasmButton(bool interactable)
		{
			if (_orgasmButton.interactable != interactable)
			{
				_orgasmButton.interactable = interactable;
			}
		}

		public void SetInteractable_OneMoreTimeButton(bool interactable)
		{
			if (_oneMoreTimeButton.interactable != interactable)
			{
				_oneMoreTimeButton.interactable = interactable;
			}
		}

		public void SetAction_OneMoreTime(Action action)
		{
			_oneMoreTimeAction = action;
			_oneMoreTimeButton.OnClick += _oneMoreTimeAction;
		}

		public void ResetAction_OneMoreTime()
		{
			if (_oneMoreTimeAction != null)
			{
				_oneMoreTimeButton.OnClick -= _oneMoreTimeAction;
			}
		}

		public LSequence_Mono[] GetAddedSequence_OneMoreTime()
		{
			return _oneMoreTimeAddedSequences;
		}

		public void SetAction_LeaveCG(Action action)
		{
			LButton[] leaveCGButtons = _leaveCGButtons;
			for (int i = 0; i < leaveCGButtons.Length; i++)
			{
				leaveCGButtons[i].SetOnClickAction(action.Invoke);
			}
		}

		public void ResetAction_LeaveCG()
		{
			LButton[] leaveCGButtons = _leaveCGButtons;
			for (int i = 0; i < leaveCGButtons.Length; i++)
			{
				leaveCGButtons[i].ResetOnClickAction();
			}
		}
	}
}
