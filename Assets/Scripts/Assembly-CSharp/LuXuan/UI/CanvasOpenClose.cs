using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FMODUnity;
using LuXuan.Audio;
using LuXuan.Audio.Unity;
using LuXuan.SceneManagement;
using UnityEngine;
using VContainer;

namespace LuXuan.UI
{
	public abstract class CanvasOpenClose : MonoBehaviour, IMenu, IUILayer
	{
		public enum OpenState
		{
			Close = 0,
			Open = 1
		}

		[Inject]
		protected readonly ISceneBuilder _sceneBuilder;

		[Inject]
		protected readonly ISceneService _sceneService;

		[Header("Open & Close")]
		[Tooltip("要控制的 Canvas。")]
		[SerializeField]
		protected Canvas _canvas;

		[Tooltip("控制開關 Canvas 的 Animator。")]
		[SerializeField]
		protected Animator _animator_OpenClose;

		[Tooltip("控制開關 Canvas 的 Animator 參數（Bool）。")]
		[SerializeField]
		protected string _animatorPara_IsOpened = "IsOpened";

		[Tooltip("開啟 Canvas 時的 Animator 狀態。")]
		[SerializeField]
		protected string _animatorState_Opened = "Opened";

		[Tooltip("關閉 Canvas 時的 Animator 狀態。")]
		[SerializeField]
		protected string _animatorState_Closed = "Closed";

		[Tooltip("開啟 Canvas 時要等動畫演出多久。")]
		[SerializeField]
		protected float _duration_Open = 0.16f;

		[Tooltip("關閉 Canvas 時要等動畫演出多久。")]
		[SerializeField]
		protected float _duration_Close = 0.16f;

		protected CancellationTokenSource _openCloseCancellation;

		[Tooltip("（選填）當開啟 Canvas 時，要播放的音效。")]
		[SerializeField]
		protected LAudioPool _audio_Open;

		[Tooltip("（選填）當開啟 Canvas 時，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		[SerializeField]
		protected EventReference m_SfxRef_Open;

		[Tooltip("（選填）當關閉 Canvas 前，要播放的音效。")]
		[SerializeField]
		protected LAudioPool _audio_Close;

		[Tooltip("（選填）當關閉 Canvas 前，要播放的 FMOD 音效。有設定時會優先於上面的 LAudioPool。")]
		[SerializeField]
		protected EventReference m_SfxRef_Close;

		[Header("UI Layer")]
		[Tooltip("階層的優先權，如果有複數 UILayer 可互動，UILayerManager 會讓玩家只能操作優先權最高的 UILayer。")]
		[SerializeField]
		protected int _priority;

		[Tooltip("當啟用時，是否要套用 UI 用的 Input Map。")]
		[SerializeField]
		protected bool _applyUIInputMap = true;

		[Tooltip("是否可被輸入取消（例如按 ESC 關閉）。關閉後僅擋輸入，程式碼仍可直接呼叫 OnCancel() 或 Close()。")]
		[SerializeField]
		protected bool _isInputCancelable = true;

		[Tooltip("是否可互動的 CanvasGroup。")]
		[SerializeField]
		protected CanvasGroup _canvasGroup;

		protected IUILayerManager _uILayerManager;

		public bool IsInitialized { get; private set; }

		public bool IsOpened { get; protected set; }

		public bool IsOpening { get; protected set; }

		public bool IsClosing { get; protected set; }

		public int Priority => _priority;

		public bool ApplyUIInputMap => _applyUIInputMap;

		public bool IsInputCancelable => _isInputCancelable;

		public bool IsInteractable
		{
			get
			{
				if (!(_canvasGroup != null))
				{
					return false;
				}
				return _canvasGroup.interactable;
			}
		}

		public abstract GameObject FirstFocusWhenInteractable { get; }

		public event Action BeforeOpened;

		public event Action Opening;

		public event Action AfterOpened;

		public event Action BeforeClosed;

		public event Action Closing;

		public event Action AfterClosed;

		public virtual void InitializeResolver(IObjectResolver objectResolver)
		{
			objectResolver.Inject(this);
		}

		public virtual void Initialize(IUILayerManager uILayerManager)
		{
			if (!IsInitialized)
			{
				_uILayerManager = uILayerManager;
				_audio_Open?.Initialize();
				_audio_Close?.Initialize();
				Close(instant: true, checkIfOpened: false, notify: false, playAudio: false);
				SetInteractable(interactable: false);
				IsInitialized = true;
			}
		}

		protected virtual void OnDestroy()
		{
			if (_uILayerManager != null)
			{
				_uILayerManager.UnregisterUILayer(this);
			}
			_audio_Open?.Dispose();
			_audio_Close?.Dispose();
			if (_openCloseCancellation != null)
			{
				_openCloseCancellation.Cancel();
				_openCloseCancellation.Dispose();
				_openCloseCancellation = null;
			}
		}

		protected CancellationToken RefreshCancellationToken(ref CancellationTokenSource cts)
		{
			if (cts != null)
			{
				cts.Cancel();
				cts.Dispose();
			}
			cts = new CancellationTokenSource();
			return cts.Token;
		}

		public void Open()
		{
			Open(instant: false, checkIfClosed: true, notify: true, playAudio: true);
		}

		public void Open(bool instant)
		{
			Open(instant, checkIfClosed: true, notify: true, playAudio: true);
		}

		public void Open(bool instant, bool checkIfClosed, bool notify, bool playAudio)
		{
			if (!CheckIfClosed(checkIfClosed))
			{
				OpenInternal(instant, notify, playAudio, RefreshCancellationToken(ref _openCloseCancellation)).Forget();
			}
		}

		public UniTask OpenAsync(bool instant)
		{
			return OpenAsync(instant, checkIfClosed: true, notify: true, playAudio: true);
		}

		public UniTask OpenAsync(bool instant, bool checkIfClosed, bool notify, bool playAudio)
		{
			if (CheckIfClosed(checkIfClosed))
			{
				return UniTask.CompletedTask;
			}
			return OpenInternal(instant, notify, playAudio, RefreshCancellationToken(ref _openCloseCancellation));
		}

		private async UniTask OpenInternal(bool instant, bool notify, bool playAudio, CancellationToken cancellationToken)
		{
			IsOpening = true;
			// Canvas first: a throw in OnBeforeOpened (e.g. localization)
			// must never leave the menu invisible/black.
			if (_canvas != null)
			{
				if (!_canvas.enabled)
				{
					_canvas.enabled = true;
				}
			}
			else if (_canvasGroup != null)
			{
				_canvasGroup.gameObject.SetActive(value: true);
			}
			if (notify)
			{
				try { OnBeforeOpened(); }
				catch (Exception e) { UnityEngine.Debug.LogException(e); }
			}
			if (playAudio)
			{
				PlayOpenCloseSfx(m_SfxRef_Open, _audio_Open, "Open");
			}
			_uILayerManager?.RegisterUILayer(this);
			if (notify)
			{
				OnOpening();
			}
			if (_animator_OpenClose != null)
			{
				_animator_OpenClose.SetBool(_animatorPara_IsOpened, value: true);
				if (!instant)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(_duration_Open), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				}
				else
				{
					_animator_OpenClose.Play(_animatorState_Opened, 0, 1f);
				}
			}
			IsOpened = true;
			IsOpening = false;
			if (notify)
			{
				OnAfterOpened();
			}
		}

		protected virtual void OnBeforeOpened()
		{
			BeforeOpened?.Invoke();
		}

		protected virtual void OnOpening()
		{
			Opening?.Invoke();
		}

		protected virtual void OnAfterOpened()
		{
			AfterOpened?.Invoke();
		}

		private bool CheckIfClosed(bool checkIfClosed)
		{
			if (checkIfClosed)
			{
				if (!IsOpened)
				{
					return IsOpening;
				}
				return true;
			}
			return false;
		}

		public void Close()
		{
			Close(instant: false, checkIfOpened: true, notify: true, playAudio: true);
		}

		public void Close(bool instant)
		{
			Close(instant, checkIfOpened: true, notify: true, playAudio: true);
		}

		public void Close(bool instant, bool checkIfOpened, bool notify, bool playAudio)
		{
			if (!CheckIfOpened(checkIfOpened))
			{
				CloseInternal(instant, notify, playAudio, RefreshCancellationToken(ref _openCloseCancellation)).Forget();
			}
		}

		public UniTask CloseAsync(bool instant)
		{
			return CloseAsync(instant, checkIfOpened: true, notify: true, playAudio: true);
		}

		public UniTask CloseAsync(bool instant, bool checkIfOpened, bool notify, bool playAudio)
		{
			if (CheckIfOpened(checkIfOpened))
			{
				return UniTask.CompletedTask;
			}
			return CloseInternal(instant, notify, playAudio, RefreshCancellationToken(ref _openCloseCancellation));
		}

		private async UniTask CloseInternal(bool instant, bool notify, bool playAudio, CancellationToken cancellationToken)
		{
			IsClosing = true;
			if (notify)
			{
				OnBeforeClosed();
			}
			if (playAudio)
			{
				PlayOpenCloseSfx(m_SfxRef_Close, _audio_Close, "Close");
			}
			_uILayerManager?.UnregisterUILayer(this);
			if (notify)
			{
				OnClosing();
			}
			if (_animator_OpenClose != null)
			{
				_animator_OpenClose.SetBool(_animatorPara_IsOpened, value: false);
				if (!instant)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(_duration_Close), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				}
				else
				{
					_animator_OpenClose.Play(_animatorState_Closed, 0, 1f);
				}
			}
			if (_canvas != null)
			{
				if (_canvas.enabled)
				{
					_canvas.enabled = false;
				}
			}
			else if (_canvasGroup != null)
			{
				_canvasGroup.gameObject.SetActive(value: false);
			}
			IsOpened = false;
			IsClosing = false;
			if (notify)
			{
				OnAfterClosed();
			}
		}

		protected virtual void OnBeforeClosed()
		{
			BeforeClosed?.Invoke();
		}

		protected virtual void OnClosing()
		{
			Closing?.Invoke();
		}

		protected virtual void OnAfterClosed()
		{
			AfterClosed?.Invoke();
		}

		private bool CheckIfOpened(bool checkIfOpened)
		{
			if (checkIfOpened)
			{
				if (IsOpened)
				{
					return IsClosing;
				}
				return true;
			}
			return false;
		}

		private void PlayOpenCloseSfx(EventReference sfxRef, LAudioPool audioPool, string defaultsKey)
		{
			if (sfxRef.IsNull)
			{
				UISfxDefaults instance = UISfxDefaults.Instance;
				if (instance != null)
				{
					instance.TryGetSfx(defaultsKey, out sfxRef);
				}
			}
			if (!sfxRef.IsNull)
			{
				RuntimeManager.PlayOneShot(sfxRef);
			}
			else
			{
				audioPool.Play();
			}
		}

		public void Toggle(bool instant)
		{
			Toggle(instant, checkIfOpenedClosed: true, notify: true, playAudio: true);
		}

		public void Toggle(bool instant, bool checkIfOpenedClosed, bool notify, bool playAudio)
		{
			if (!IsOpened)
			{
				Open(instant, checkIfOpenedClosed, notify, playAudio);
			}
			else
			{
				Close(instant, checkIfOpenedClosed, notify, playAudio);
			}
		}

		public UniTask ToggleAsync(bool instant)
		{
			return ToggleAsync(instant, checkIfOpenedClosed: true, notify: true, playAudio: true);
		}

		public UniTask ToggleAsync(bool instant, bool checkIfOpenedClosed, bool notify, bool playAudio)
		{
			if (!IsOpened)
			{
				return OpenAsync(instant, checkIfOpenedClosed, notify, playAudio);
			}
			return CloseAsync(instant, checkIfOpenedClosed, notify, playAudio);
		}

		public virtual void SetInteractable(bool interactable)
		{
			if (!(_canvasGroup == null))
			{
				_canvasGroup.interactable = interactable;
				_canvasGroup.blocksRaycasts = interactable;
			}
		}

		public abstract void OnCancel();
	}
}
