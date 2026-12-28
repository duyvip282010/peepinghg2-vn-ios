using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Audio.Unity;
using UnityEngine;

namespace LuXuan.Logo
{
	public class LogoPlayer_Animator : LogoPlayer
	{
		[Tooltip("要做顯示演出的 Animator。")]
		[SerializeField]
		private Animator _animator;

		[Tooltip("（選填）動畫事件的音效播放器。")]
		[SerializeField]
		private AnimationEventAudioPlayer _animationEventAudioPlayer;

		[Tooltip("是否要忽略 TimeScale。")]
		public bool IgnoreTimeScale;

		[Tooltip("顯示前的延遲，避免 Logo 之間切換的太無縫接軌。")]
		public float ShowDelay = 1f;

		[Tooltip("需花費多久顯示。")]
		public float ShowDuration = 0.15f;

		[Tooltip("需要維持顯示多久。")]
		public float HoldDuration = 2.5f;

		[Tooltip("需花費多久隱藏。")]
		public float HideDuration = 0.15f;

		[Tooltip("顯示的動畫參數名稱。")]
		public string ShowAniParaName = "Show";

		public override async UniTask PlayAsync(CancellationToken skipToken)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(ShowDelay), IgnoreTimeScale);
			_animator.SetBool(ShowAniParaName, value: true);
			if (!(await UniTask.Delay(TimeSpan.FromSeconds(ShowDuration), IgnoreTimeScale, PlayerLoopTiming.Update, skipToken).SuppressCancellationThrow()))
			{
				await UniTask.Delay(TimeSpan.FromSeconds(HoldDuration), IgnoreTimeScale, PlayerLoopTiming.Update, skipToken).SuppressCancellationThrow();
			}
			_animator.SetBool(ShowAniParaName, value: false);
			if (_animationEventAudioPlayer != null)
			{
				_animationEventAudioPlayer.StopAllAudio();
			}
			await UniTask.Delay(TimeSpan.FromSeconds(HideDuration), IgnoreTimeScale);
		}
	}
}
