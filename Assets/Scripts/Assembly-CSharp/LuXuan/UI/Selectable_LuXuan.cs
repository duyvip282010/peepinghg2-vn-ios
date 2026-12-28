using System;
using LuXuan.Audio;
using LuXuan.Audio.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public class Selectable_LuXuan : Selectable
	{
		[Tooltip("當滑鼠進入時自動選擇。")]
		public bool AutoSelectWhenHightlighted = true;

		[Tooltip("是否要在 Selected 的情況下仍能夠播放 Highlighted 的轉場效果。")]
		public bool PlayHighlightedTransitionWhenSelected;

		public Action OnPointerEnterAction;

		public Action OnPointerExitAction;

		private bool _forceSelected;

		private UITransition _uiTransition;

		private UIAudio _uiAudio;

		public bool IsForceSelected => _forceSelected;

		public UITransition UITransition => _uiTransition;

		public bool IsTransitionable
		{
			get
			{
				if (Application.isPlaying && _uiTransition != null)
				{
					return gameObject.activeInHierarchy;
				}
				return false;
			}
		}

		public UIAudio UIAudio => _uiAudio;

		public bool IsAudible
		{
			get
			{
				if (Application.isPlaying && UIAudio != null && IsActive() && IsInteractable() && gameObject.activeInHierarchy)
				{
					if (targetGraphic != null && targetGraphic.canvas != null)
					{
						return targetGraphic.canvas.enabled;
					}
					return false;
				}
				return false;
			}
		}

		protected sealed override void Awake()
		{
			base.Awake();
			if (Application.isPlaying)
			{
				_uiTransition = GetComponent<UITransition>();
				_uiAudio = GetComponent<UIAudio>();
				AwakeIfApplicationPlaying();
			}
		}

		protected sealed override void OnDestroy()
		{
			base.OnDestroy();
			if (Application.isPlaying)
			{
				OnDestroyIfApplicationPlaying();
			}
		}

		protected virtual void AwakeIfApplicationPlaying()
		{
		}

		protected virtual void OnDestroyIfApplicationPlaying()
		{
		}

		public void SetForceSelected(bool on)
		{
			if (_forceSelected != on)
			{
				_forceSelected = on;
				if (Application.isPlaying && gameObject.activeInHierarchy)
				{
					DoStateTransition(currentSelectionState, instant: false);
				}
			}
		}

		public override void OnSelect(BaseEventData eventData)
		{
			base.OnSelect(eventData);
			PlayAudio("OnSelect");
		}

		public override void OnMove(AxisEventData eventData)
		{
			base.OnMove(eventData);
			PlayAudio("OnMove");
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (IsActive() && IsInteractable())
			{
				if (AutoSelectWhenHightlighted)
				{
					EventSystem.current.SetSelectedGameObject(gameObject, eventData);
				}
				if (PlayHighlightedTransitionWhenSelected)
				{
					DoUITransition(UITranstionState.Highlighted, instant: false);
				}
				PlayAudio("OnPointerEnter");
				OnPointerEnterAction?.Invoke();
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			OnPointerExitAction?.Invoke();
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			PlayAudio("OnPointerDown");
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			if (gameObject.activeInHierarchy)
			{
				if (_forceSelected && state == SelectionState.Normal)
				{
					state = SelectionState.Selected;
				}
				base.DoStateTransition(state, instant);
				DoUITransition((UITranstionState)state, instant);
			}
		}

		public virtual void DoUITransition(UITranstionState state, bool instant)
		{
			if (IsTransitionable)
			{
				UITransition.DoTransition(this, state, instant);
			}
		}

		public virtual void KillUITransition(bool killAfterCompleted)
		{
			if (Application.isPlaying && !(_uiTransition == null))
			{
				UITransition.KillTransition(killAfterCompleted);
			}
		}

		public void PlayAudio(string key)
		{
			if (IsAudible)
			{
				UIAudio.Play(key);
			}
		}

		public void StopAudio(string key, bool release = false, AudioStopMode stopMode = AudioStopMode.FadeOut)
		{
			if (Application.isPlaying && !(UIAudio == null) && UIAudio != null)
			{
				UIAudio.Stop(key, release, stopMode);
			}
		}

		public void PauseAudio(string key)
		{
			if (IsAudible)
			{
				UIAudio.Pause(key);
			}
		}

		public void ResumeAudio(string key)
		{
			if (IsAudible)
			{
				UIAudio.Resume(key);
			}
		}

		public void ReleaseAudio(string key)
		{
			if (Application.isPlaying && !(UIAudio == null) && UIAudio != null)
			{
				UIAudio.Release(key);
			}
		}
	}
}
