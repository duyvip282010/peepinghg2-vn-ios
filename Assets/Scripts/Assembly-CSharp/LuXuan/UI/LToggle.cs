using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LuXuan.UI
{
	[RequireComponent(typeof(RectTransform))]
	public class LToggle : Selectable_LuXuan, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		[Tooltip("觸發 Submit 後需要延遲多久到原本的非 Pressed 的狀態，主要是為了模擬按下滑鼠的演出。")]
		[SerializeField]
		private float _submitFinishDelay = 0.15f;

		[Tooltip("是否為開啟中？")]
		[SerializeField]
		private bool _isOn;

		[Tooltip("（選填）切換時的轉場效果。")]
		[SerializeField]
		private LToggleTransition _toggleTransition;

		private CancellationTokenSource _submitCancellation;

		private bool _isHovering;

		private bool _isToggleDisabled;

		private bool _isPressed;

		public Action<bool> OnSwitch;

		public UnityEvent<bool> OnSwitchUnityEvent;

		public float SubmitFinishDelay
		{
			get
			{
				return _submitFinishDelay;
			}
			set
			{
				_submitFinishDelay = value;
			}
		}

		public bool IsSubmitting { get; private set; }

		public LToggleTransition ToggleTransition => _toggleTransition;

		public LToggleGroup ToggleGroup { get; private set; }

		protected override void AwakeIfApplicationPlaying()
		{
			SwitchInternal(_isOn, notifyEvent: false, playAudio: false, instantTransition: true);
		}

		protected override void OnDestroyIfApplicationPlaying()
		{
			base.OnDestroyIfApplicationPlaying();
			if (_submitCancellation != null)
			{
				_submitCancellation.Cancel();
				_submitCancellation.Dispose();
				_submitCancellation = null;
			}
		}

		public void SetToggleGroup(LToggleGroup toggleGroup)
		{
			ToggleGroup = toggleGroup;
		}

		public void Switch(bool isOn)
		{
			Switch(isOn, notifyEvent: true);
		}

		public virtual void Switch(bool isOn, bool notifyEvent, bool playAudio = true, bool instantTransition = false)
		{
			if (ToggleGroup != null)
			{
				ToggleGroup.SwitchToToggle(this, ignoreSameToggle: true, notifyEvent, playAudio, instantTransition);
			}
			else
			{
				SwitchInternal(isOn, notifyEvent, playAudio, instantTransition);
			}
		}

		internal void SwitchInternal(bool isOn, bool notifyEvent, bool playAudio, bool instantTransition)
		{
			UISystemProfilerApi.AddMarker("LToggle.Switch", this);
			if (_isOn != isOn)
			{
				_isOn = isOn;
			}
			if (!IsSubmitting)
			{
				if (_isToggleDisabled)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.DisabledOn : ToggleTranstionState.DisabledOff, instantTransition);
				}
				else if (_isPressed)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.PressedOn : ToggleTranstionState.PressedOff, instantTransition);
				}
				else if (_isHovering)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.HoverOn : ToggleTranstionState.HoverOff, instantTransition);
				}
				else
				{
					DoToggleTransition(_isOn, instantTransition);
				}
			}
			if (playAudio)
			{
				PlayAudio(isOn ? "OnSwitch" : "OffSwitch");
			}
			if (notifyEvent)
			{
				OnSwitch?.Invoke(isOn);
				OnSwitchUnityEvent?.Invoke(isOn);
			}
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			base.DoStateTransition(state, instant);
			bool isToggleDisabled = _isToggleDisabled;
			_isToggleDisabled = state == SelectionState.Disabled;
			bool isPressed = _isPressed;
			_isPressed = state == SelectionState.Pressed;
			if (_isToggleDisabled)
			{
				DoToggleTransitionState(_isOn ? ToggleTranstionState.DisabledOn : ToggleTranstionState.DisabledOff, instant);
			}
			else if (_isPressed)
			{
				DoToggleTransitionState(_isOn ? ToggleTranstionState.PressedOn : ToggleTranstionState.PressedOff, instant);
			}
			else if (isToggleDisabled | isPressed)
			{
				RestoreToggleVisual(instant);
			}
		}

		private void RestoreToggleVisual(bool instant)
		{
			if (_isHovering)
			{
				DoToggleTransitionState(_isOn ? ToggleTranstionState.HoverOn : ToggleTranstionState.HoverOff, instant);
			}
			else
			{
				DoToggleTransition(_isOn, instant);
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (IsActive() && IsInteractable())
			{
				_isHovering = true;
				if (!_isPressed)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.HoverOn : ToggleTranstionState.HoverOff, instant: false);
				}
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			_isHovering = false;
			if (!_isToggleDisabled && !_isPressed)
			{
				DoToggleTransition(_isOn, instant: false);
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (IsActive() && IsInteractable() && eventData.button == PointerEventData.InputButton.Left)
			{
				Switch(!_isOn);
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			if (!IsActive() || !IsInteractable())
			{
				return;
			}
			Switch(!_isOn);
			if (IsActive() && IsInteractable())
			{
				if (_submitCancellation != null)
				{
					_submitCancellation.Cancel();
					_submitCancellation.Dispose();
				}
				_submitCancellation = new CancellationTokenSource();
				OnSubmitInternal(_submitCancellation.Token).Forget();
			}
		}

		private async UniTask OnSubmitInternal(CancellationToken cancellationToken)
		{
			IsSubmitting = true;
			DoStateTransition(SelectionState.Pressed, instant: false);
			if (!(await UniTask.Delay(TimeSpan.FromSeconds(_submitFinishDelay), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow()))
			{
				if (!IsActive() || !IsInteractable())
				{
					DoStateTransition(SelectionState.Normal, instant: false);
					IsSubmitting = false;
					return;
				}
				DoToggleTransition(_isOn, instant: false);
				DoStateTransition(currentSelectionState, instant: false);
			}
			IsSubmitting = false;
		}

		public bool IsOnSwitchActionNull()
		{
			return OnSwitch == null;
		}

		public void SetOnSwitchAction(Action<bool> action)
		{
			OnSwitch = action;
		}

		public void ResetOnSwitchAction()
		{
			OnSwitch = null;
		}

		public void DoToggleTransition(bool isOn, bool instant)
		{
			if (!(_toggleTransition == null))
			{
				_toggleTransition.DoTransition((!isOn) ? ToggleTranstionState.Off : ToggleTranstionState.On, instant);
			}
		}

		private void DoToggleTransitionState(ToggleTranstionState state, bool instant)
		{
			if (!(_toggleTransition == null))
			{
				_toggleTransition.DoTransition(state, instant);
			}
		}

		public void KillToggleTransition(bool killAfterCompleted)
		{
			if (!(_toggleTransition == null))
			{
				_toggleTransition.KillTransition(killAfterCompleted);
			}
		}

		public void SetToggleTransition(LToggleTransition toggleTransition)
		{
			if (_toggleTransition == toggleTransition)
			{
				return;
			}
			if (_toggleTransition != null)
			{
				_toggleTransition.KillTransition(killAfterCompleted: false);
			}
			_toggleTransition = toggleTransition;
			if (!IsSubmitting)
			{
				if (_isToggleDisabled)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.DisabledOn : ToggleTranstionState.DisabledOff, instant: true);
				}
				else if (_isPressed)
				{
					DoToggleTransitionState(_isOn ? ToggleTranstionState.PressedOn : ToggleTranstionState.PressedOff, instant: true);
				}
				else
				{
					RestoreToggleVisual(instant: true);
				}
			}
		}
	}
}
