using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PeepingHG2.View
{
	public class VideoPlayerPetCameraPlayer : IPetCameraVideoPlayer
	{
		private readonly VideoPlayer _vp;

		private readonly RawImage _display;

		private RenderTexture _rt;

		private CancellationTokenSource _tickCts;

		private bool _isPrepared;

		private bool _isPreparing;

		private bool _playAfterPrepare;

		private bool _isPrimingFirstFrame;

		public float Duration { get; private set; }

		public float CurrentTime
		{
			get
			{
				if (!(_vp != null))
				{
					return 0f;
				}
				return (float)_vp.time;
			}
		}

		public bool IsPlaying { get; private set; }

		public long CurrentFrame
		{
			get
			{
				if (!(_vp != null) || !_isPrepared || !(_vp.targetTexture != null))
				{
					return -1L;
				}
				return _vp.frame;
			}
		}

		public event Action<float> OnProgress;

		public event Action OnPlayStateChanged;

		public event Action OnCompleted;

		public VideoPlayerPetCameraPlayer(VideoPlayer videoPlayer, RawImage display)
		{
			_vp = videoPlayer;
			_display = display;
			if (_vp != null)
			{
				_vp.playOnAwake = false;
				_vp.isLooping = false;
				_vp.waitForFirstFrame = true;
				_vp.renderMode = VideoRenderMode.RenderTexture;
				_vp.prepareCompleted += HandlePrepared;
				_vp.loopPointReached += HandleReachedEnd;
				_vp.errorReceived += HandleError;
			}
		}

		public void Load(PPPetCameraVideoSource source)
		{
			if (_vp != null)
			{
				CancelPriming();
				_vp.Stop();
			}
			IsPlaying = false;
			CancelTick();
			_isPrepared = false;
			_isPreparing = false;
			_playAfterPrepare = false;
			Duration = 0f;
			if (_vp == null || source == null || !source.HasContent)
			{
				OnProgress?.Invoke(0f);
				return;
			}
			if (source.Clip != null)
			{
				_vp.source = VideoSource.VideoClip;
				_vp.clip = source.Clip;
			}
			else
			{
				_vp.source = VideoSource.Url;
				_vp.url = source.Url;
			}
			TryPrepare();
		}

		private void TryPrepare()
		{
			if (!(_vp == null) && !_isPrepared && !_isPreparing && _vp.isActiveAndEnabled)
			{
				_isPreparing = true;
				_vp.Prepare();
			}
		}

		private void HandlePrepared(VideoPlayer vp)
		{
			_isPrepared = true;
			_isPreparing = false;
			Duration = (float)_vp.length;
			EnsureRenderTexture((int)_vp.width, (int)_vp.height);
			_vp.time = 0.0;
			OnProgress?.Invoke(0f);
			if (_playAfterPrepare)
			{
				_playAfterPrepare = false;
				Play();
			}
			else
			{
				PrimeFirstFrame();
			}
		}

		private void PrimeFirstFrame()
		{
			_isPrimingFirstFrame = true;
			SetPrimingMute(mute: true);
			_vp.sendFrameReadyEvents = true;
			_vp.frameReady += HandleFrameReady;
			_vp.Play();
		}

		private void HandleFrameReady(VideoPlayer vp, long frameIdx)
		{
			_vp.frameReady -= HandleFrameReady;
			_vp.sendFrameReadyEvents = false;
			SetPrimingMute(mute: false);
			if (_isPrimingFirstFrame && !IsPlaying)
			{
				_vp.Pause();
				_vp.time = 0.0;
				OnProgress?.Invoke(0f);
			}
			_isPrimingFirstFrame = false;
		}

		private void CancelPriming()
		{
			_vp.frameReady -= HandleFrameReady;
			_vp.sendFrameReadyEvents = false;
			if (_isPrimingFirstFrame)
			{
				SetPrimingMute(mute: false);
				_isPrimingFirstFrame = false;
			}
		}

		private void SetPrimingMute(bool mute)
		{
			for (ushort num = 0; num < _vp.audioTrackCount; num++)
			{
				switch (_vp.audioOutputMode)
				{
				case VideoAudioOutputMode.Direct:
					_vp.SetDirectAudioMute(num, mute);
					break;
				case VideoAudioOutputMode.AudioSource:
				{
					AudioSource targetAudioSource = _vp.GetTargetAudioSource(num);
					if (targetAudioSource != null)
					{
						targetAudioSource.mute = mute;
					}
					break;
				}
				}
			}
		}

		private void EnsureRenderTexture(int width, int height)
		{
			if (width <= 0 || height <= 0)
			{
				width = 1280;
				height = 720;
			}
			if (_rt != null && (_rt.width != width || _rt.height != height))
			{
				ReleaseRenderTexture();
			}
			if (_rt == null)
			{
				_rt = new RenderTexture(width, height, 0);
				_rt.Create();
			}
			_vp.targetTexture = _rt;
			if (_display != null)
			{
				_display.texture = _rt;
			}
		}

		public void Play()
		{
			if (_vp == null)
			{
				return;
			}
			if (!_isPrepared)
			{
				_playAfterPrepare = true;
				TryPrepare();
			}
			else if (!IsPlaying)
			{
				if (_vp.time >= _vp.length - 0.05)
				{
					_vp.time = 0.0;
				}
				_vp.Play();
				IsPlaying = true;
				OnPlayStateChanged?.Invoke();
				TickLoop(RefreshTickToken()).Forget();
			}
		}

		public void Pause()
		{
			if (!(_vp == null) && IsPlaying)
			{
				_vp.Pause();
				IsPlaying = false;
				CancelTick();
				OnPlayStateChanged?.Invoke();
			}
		}

		public void Seek(float seconds)
		{
			if (!(_vp == null))
			{
				double num = Mathf.Clamp(seconds, 0f, Duration);
				_vp.time = num;
				OnProgress?.Invoke((float)num);
			}
		}

		public void Stop()
		{
			IsPlaying = false;
			CancelTick();
			if (_vp != null)
			{
				CancelPriming();
				_vp.Stop();
				_vp.prepareCompleted -= HandlePrepared;
				_vp.loopPointReached -= HandleReachedEnd;
				_vp.errorReceived -= HandleError;
				_vp.targetTexture = null;
			}
			if (_display != null)
			{
				_display.texture = null;
			}
			ReleaseRenderTexture();
		}

		private void HandleError(VideoPlayer vp, string message)
		{
			PPLog.Error("[VideoPlayerPetCameraPlayer] 播放錯誤：" + message);
			_isPreparing = false;
			_playAfterPrepare = false;
			IsPlaying = false;
			CancelTick();
		}

		private void HandleReachedEnd(VideoPlayer vp)
		{
			IsPlaying = false;
			CancelTick();
			OnProgress?.Invoke(Duration);
			OnPlayStateChanged?.Invoke();
			OnCompleted?.Invoke();
		}

		private async UniTaskVoid TickLoop(CancellationToken token)
		{
			while (IsPlaying && !token.IsCancellationRequested)
			{
				await UniTask.Yield(PlayerLoopTiming.Update);
				if (token.IsCancellationRequested || _vp == null)
				{
					break;
				}
				OnProgress?.Invoke((float)_vp.time);
			}
		}

		private CancellationToken RefreshTickToken()
		{
			CancelTick();
			_tickCts = new CancellationTokenSource();
			return _tickCts.Token;
		}

		private void CancelTick()
		{
			if (_tickCts != null)
			{
				_tickCts.Cancel();
				_tickCts.Dispose();
				_tickCts = null;
			}
		}

		private void ReleaseRenderTexture()
		{
			if (_rt != null)
			{
				_rt.Release();
				UnityEngine.Object.Destroy(_rt);
				_rt = null;
			}
		}
	}
}
