using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LuXuan.UI
{
	public class MultipleClickButton : LButton
	{
		[Tooltip("滑鼠需要點擊幾次才能觸發。")]
		public int ClickCount = 2;

		[Tooltip("需要在多少時間內點擊下一次才不會中斷連擊。")]
		public float ClickTimeLimit = 0.5f;

		protected CancellationTokenSource _countdownCts;

		public int CurrentClickCount { get; protected set; }

		protected override void OnDestroyIfApplicationPlaying()
		{
			base.OnDestroyIfApplicationPlaying();
			_countdownCts?.Dispose();
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (IsActive() && IsInteractable() && eventData.button == PointerEventData.InputButton.Left)
			{
				CurrentClickCount++;
				ClickCountdownAsync().Forget();
				if (CurrentClickCount >= ClickCount)
				{
					Press();
					CurrentClickCount = 0;
				}
			}
		}

		protected async UniTaskVoid ClickCountdownAsync()
		{
			if (_countdownCts != null)
			{
				_countdownCts.Cancel();
				_countdownCts.Dispose();
			}
			_countdownCts = new CancellationTokenSource();
			await UniTask.Delay(TimeSpan.FromSeconds(ClickTimeLimit), ignoreTimeScale: true, PlayerLoopTiming.Update, _countdownCts.Token);
			CurrentClickCount = 0;
			_countdownCts.Dispose();
			_countdownCts = null;
		}
	}
}
