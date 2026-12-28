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
	public class LButton : Selectable_LuXuan, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		[Tooltip("觸發 Submit 後需要延遲多久到原本的非 Pressed 的狀態，主要是為了模擬按下滑鼠的演出。")]
		[SerializeField]
		private float _submitFinishDelay = 0.15f;

		[Tooltip("點擊後是否要自動解除按鈕 Pressed 狀態")]
		[ParamLabel("自動回彈")]
		[SerializeField]
		private bool isClearPressStateAfterClick;

		private CancellationTokenSource _submitCancellation;

		public UnityEvent OnClickUnityEvent = new UnityEvent();

		public bool IsSubmitting { get; private set; }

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

		public event Action OnClick;

		public void ClearOnClick()
		{
			OnClick = null;
		}

		protected override void AwakeIfApplicationPlaying()
		{
			base.AwakeIfApplicationPlaying();
			DoStateTransition(SelectionState.Normal, instant: true);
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

		public void Press()
		{
			Press(notifyEvent: true);
		}

		public virtual void Press(bool notifyEvent, bool playAudio = true)
		{
			PressInternal(notifyEvent, playAudio);
		}

		internal void PressInternal(bool notifyEvent, bool playAudio)
		{
			UISystemProfilerApi.AddMarker("LButton.Press", this);
			if (playAudio)
			{
				PlayAudio("OnPress");
			}
			if (notifyEvent)
			{
				OnClick?.Invoke();
				OnClickUnityEvent?.Invoke();
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (IsActive() && IsInteractable() && eventData.button == PointerEventData.InputButton.Left)
			{
				Press();
			}
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			if (isClearPressStateAfterClick)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			if (!IsActive() || !IsInteractable())
			{
				return;
			}
			Press();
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
				DoStateTransition(currentSelectionState, instant: false);
			}
			IsSubmitting = false;
		}

		public bool IsOnClickActionNull()
		{
			return OnClick == null;
		}

		public void SetOnClickAction(Action action)
		{
			OnClick = action;
		}

		public void ResetOnClickAction()
		{
			OnClick = null;
		}
	}
}
