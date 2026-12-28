using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public class NotificationTipTabModel_PushTransition : NotificationTipTabModel
	{
		[Tooltip("要做顯示和隱藏轉場的 RectTransform。")]
		[SerializeField]
		private RectTransform _transitionRecTrans;

		[Tooltip("轉場時間。")]
		[SerializeField]
		private float _transitionDuration = 0.25f;

		[Tooltip("轉場的起始位置。")]
		[SerializeField]
		private Vector3 _transitionStartPos;

		[Tooltip("轉場的終點位置。")]
		[SerializeField]
		private Vector3 _transitionFinalPos;

		[Tooltip("轉場時是否要切齊整數做移動。")]
		[SerializeField]
		private bool _transitionSnapping;

		private TweenerCore<Vector3, Vector3, VectorOptions> _transitionTweener;

		public override void ResetContent()
		{
			base.ResetContent();
			if (_transitionRecTrans.localPosition != _transitionStartPos)
			{
				_transitionRecTrans.localPosition = _transitionStartPos;
			}
		}

		public override async UniTask ShowTransitionAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			if (_transitionTweener.IsActive())
			{
				_transitionTweener.Kill();
			}
			_transitionTweener = _transitionRecTrans.DOLocalMove(_transitionFinalPos, _transitionDuration, _transitionSnapping).SetUpdate(isIndependentUpdate: true);
			await UniTask.WaitWhile(() => _transitionTweener.IsActive(), PlayerLoopTiming.Update, cancellationToken);
		}

		public override async UniTask HideTransitionAsync()
		{
			if (_transitionTweener.IsActive())
			{
				_transitionTweener.Kill();
			}
			_transitionTweener = _transitionRecTrans.DOLocalMove(_transitionStartPos, _transitionDuration, _transitionSnapping).SetUpdate(isIndependentUpdate: true);
			await _transitionTweener.AsyncWaitForCompletion();
		}
	}
}
