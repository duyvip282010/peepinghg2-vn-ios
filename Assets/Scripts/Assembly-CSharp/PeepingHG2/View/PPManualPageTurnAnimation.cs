using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Animator))]
	public class PPManualPageTurnAnimation : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[Tooltip("翻頁狀態名稱（turnPage.controller 裡的狀態）")]
		[SerializeField]
		private string _stateName = "Animation-Manual-menu";

		[Tooltip("保險：超過這個秒數還沒偵測到播畢就視為結束（避免 Animator 被剔除等狀況卡住）")]
		[SerializeField]
		private float _finishTimeout = 3f;

		private int _stateHash;

		private CancellationTokenSource _cts;

		public bool IsPlaying { get; private set; }

		public bool HasHiddenFired { get; private set; }

		public event Action OnContentHidden;

		public event Action OnFinished;

		private void Awake()
		{
			if (_animator == null)
			{
				_animator = GetComponent<Animator>();
			}
			_stateHash = Animator.StringToHash(_stateName);
		}

		private void OnDisable()
		{
			CancelWatch();
			IsPlaying = false;
			HasHiddenFired = false;
		}

		private void OnDestroy()
		{
			CancelWatch();
		}

		public void Play()
		{
			if (_animator == null || !_animator.isActiveAndEnabled)
			{
				OnContentHidden?.Invoke();
				OnFinished?.Invoke();
				return;
			}
			CancelWatch();
			IsPlaying = true;
			HasHiddenFired = false;
			_animator.Play(_stateHash, 0, 0f);
			_animator.Update(0f);
			_cts = new CancellationTokenSource();
			WatchFinish(_cts.Token).Forget();
		}

		public void AnimationEvent_OnContentHidden()
		{
			if (IsPlaying && !HasHiddenFired)
			{
				HasHiddenFired = true;
				OnContentHidden?.Invoke();
			}
		}

		private async UniTask WatchFinish(CancellationToken token)
		{
			float startTime = Time.unscaledTime;
			bool flag2;
			bool flag3;
			bool flag4;
			do
			{
				if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow())
				{
					return;
				}
				AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
				bool flag = currentAnimatorStateInfo.shortNameHash == _stateHash;
				flag2 = flag && currentAnimatorStateInfo.normalizedTime >= 1f;
				flag3 = !flag && !_animator.IsInTransition(0);
				flag4 = Time.unscaledTime - startTime > _finishTimeout;
			}
			while (!(flag2 | flag3 | flag4));
			IsPlaying = false;
			if (!HasHiddenFired)
			{
				HasHiddenFired = true;
				OnContentHidden?.Invoke();
			}
			OnFinished?.Invoke();
		}

		private void CancelWatch()
		{
			if (_cts != null)
			{
				_cts.Cancel();
				_cts.Dispose();
				_cts = null;
			}
		}
	}
}
