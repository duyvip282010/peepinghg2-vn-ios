using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LuXuan.Logo
{
	public class Logo : MonoBehaviour, ILogo
	{
		[Tooltip("跳過的輸入。")]
		[SerializeField]
		private InputAction _skipInputAction;

		[Tooltip("Logo 的播放器。")]
		[SerializeField]
		private LogoPlayer[] _players;

		public void PlayLogo(Action onCompleted)
		{
			PlayLogoAsync().ContinueWith(onCompleted).Forget();
		}

		public async UniTask PlayLogoAsync()
		{
			CancellationTokenSource skipCts = null;
			SetSkipInputAction(Skip);
			for (int i = 0; i < _players.Length; i++)
			{
				skipCts = new CancellationTokenSource();
				await _players[i].PlayAsync(skipCts.Token);
				skipCts.Dispose();
			}
			TearDownSkipInputAction(Skip);
			void Skip(InputAction.CallbackContext ctx)
			{
				skipCts?.Cancel();
			}
		}

		private void SetSkipInputAction(Action<InputAction.CallbackContext> action)
		{
			_skipInputAction.Enable();
			_skipInputAction.performed += action;
		}

		private void TearDownSkipInputAction(Action<InputAction.CallbackContext> action)
		{
			_skipInputAction.Disable();
			_skipInputAction.performed -= action;
		}
	}
}
