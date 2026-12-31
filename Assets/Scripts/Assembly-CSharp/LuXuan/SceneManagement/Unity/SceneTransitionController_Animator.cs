using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.SceneManagement.Unity
{
	public class SceneTransitionController_Animator : SceneTransitionController
	{
		[Serializable]
		public class TransitionGroup
		{
			[Tooltip("轉場效果的種類")]
			[SerializeField]
			private string _contextId;

			[Tooltip("此轉場所使用的 Canvas。")]
			[SerializeField]
			private Canvas _canvas;

			[Tooltip("此轉場所需的 Animator。")]
			[SerializeField]
			private Animator _animator;

			[Tooltip("Animator 要觸發的 Bool 參數。")]
			[SerializeField]
			private string _boolParam = "";

			[Tooltip("離開場景時要等待多久，通常會是轉場動畫的時長。")]
			[SerializeField]
			private float _leaveDuration = 0.166f;

			[Tooltip("進入場景時要等待多久，通常會是轉場動畫的時長。")]
			[SerializeField]
			private float _enterDuration = 0.166f;

			public string ContextId => _contextId;

			public bool IsTransitioning { get; private set; }

			public UniTask LeaveSceneAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				if (IsTransitioning)
				{
					return UniTask.CompletedTask;
				}
				return LeaveSceneInternal(cancellationToken);
			}

			private async UniTask LeaveSceneInternal(CancellationToken cancellationToken = default(CancellationToken))
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					IsTransitioning = true;
					try
					{
						if (_animator != null) _animator.SetBool(_boolParam, value: true);
						if (_canvas != null && !_canvas.enabled) _canvas.enabled = true;
						await UniTask.Delay(TimeSpan.FromSeconds(_leaveDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
					}
					finally { IsTransitioning = false; }
					// Fail-safe: if scene load/build throws or hangs, the
					// black overlay must not stay up forever.
					ForceEnterWatchdog().Forget();
				}
			}

			private async UniTaskVoid ForceEnterWatchdog()
			{
				await UniTask.Delay(TimeSpan.FromSeconds(25), ignoreTimeScale: true);
				if (_canvas != null && _canvas.enabled)
				{
					UnityEngine.Debug.LogError("[SceneTransition] Watchdog: enter never ran, force-clearing black overlay.");
					_canvas.enabled = false;
					IsTransitioning = false;
					try { if (_animator != null) _animator.SetBool(_boolParam, value: false); } catch { }
				}
			}

			public UniTask EnterSceneAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				if (IsTransitioning)
				{
					return UniTask.CompletedTask;
				}
				return EnterSceneInternal(cancellationToken);
			}

			private async UniTask EnterSceneInternal(CancellationToken cancellationToken = default(CancellationToken))
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					IsTransitioning = true;
					try
					{
						await UniTask.DelayFrame(1);
						if (_animator != null) _animator.SetBool(_boolParam, value: false);
						await UniTask.Delay(TimeSpan.FromSeconds(_enterDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
					}
					finally
					{
						if (_canvas != null) _canvas.enabled = false;
						IsTransitioning = false;
					}
				}
			}
		}

		[Tooltip("轉場效果的群組，用於設置複數個轉場效果。")]
		[SerializeField]
		private List<TransitionGroup> _transitionGroups;

		public override bool IsAllTransitioning
		{
			get
			{
				if (_transitionGroups == null || _transitionGroups.Count <= 0)
				{
					return false;
				}
				return _transitionGroups.Exists((TransitionGroup x) => x.IsTransitioning);
			}
		}

		public override UniTask WaitForAllTransition()
		{
			return UniTask.WaitWhile(() => IsAllTransitioning);
		}

		public override UniTask LeaveSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (_transitionGroups == null || _transitionGroups.Count <= 0)
			{
				PPLog.Warning("[SceneTransitionController_Animator.LeaveScene] TransitionGroup 為 null 或空的，請檢查。");
				return UniTask.CompletedTask;
			}
			TransitionGroup transitionGroup = _transitionGroups.Find((TransitionGroup x) => x.ContextId == context);
			if (transitionGroup != null)
			{
				return transitionGroup.LeaveSceneAsync(cancellationToken);
			}
			PPLog.Warning($"[SceneTransitionController_Animator.LeaveScene] 找不到情境 ID 為 {context} 的 TransitionGroup，請檢查。");
			return UniTask.CompletedTask;
		}

		public override UniTask EnterSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (_transitionGroups == null || _transitionGroups.Count <= 0)
			{
				PPLog.Warning("[SceneTransitionController_Animator.EnterScene] TransitionGroup 為 null 或空的，請檢查。");
				return UniTask.CompletedTask;
			}
			TransitionGroup transitionGroup = _transitionGroups.Find((TransitionGroup x) => x.ContextId == context);
			if (transitionGroup != null)
			{
				return transitionGroup.EnterSceneAsync(cancellationToken);
			}
			PPLog.Warning($"[SceneTransitionController_Animator.EnterScene] 找不到情境 ID 為 {context} 的 TransitionGroup，請檢查。");
			return UniTask.CompletedTask;
		}
	}
}
