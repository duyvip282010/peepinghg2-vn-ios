using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public class NotificationTipTabModel_AlphaTransition : NotificationTipTabModel
	{
		[Tooltip("要做顯示和隱藏轉場的 Canvas Group。")]
		[SerializeField]
		private CanvasGroup _transitionCanvasGroup;

		[Tooltip("轉場時間。")]
		[SerializeField]
		private float _transitionDuration = 0.25f;

		private TweenerCore<float, float, FloatOptions> _transitionTweener;

		public override void ResetContent()
		{
			base.ResetContent();
			if (_transitionCanvasGroup.alpha != 0f)
			{
				_transitionCanvasGroup.alpha = 0f;
			}
		}

		public override async UniTask ShowTransitionAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			if (_transitionTweener.IsActive())
			{
				_transitionTweener.Kill();
			}
			_transitionTweener = _transitionCanvasGroup.DOFade(1f, _transitionDuration).SetUpdate(isIndependentUpdate: true);
			await UniTask.WaitWhile(() => _transitionTweener.IsActive(), PlayerLoopTiming.Update, cancellationToken);
		}

		public override async UniTask HideTransitionAsync()
		{
			if (_transitionTweener.IsActive())
			{
				_transitionTweener.Kill();
			}
			_transitionTweener = _transitionCanvasGroup.DOFade(0f, _transitionDuration).SetUpdate(isIndependentUpdate: true);
			await _transitionTweener.AsyncWaitForCompletion();
		}
	}
}
