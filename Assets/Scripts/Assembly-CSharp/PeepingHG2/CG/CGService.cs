using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.Audio;
using LuXuan.SceneManagement;
using PeepingHG2.Camera;

namespace PeepingHG2.CG
{
	public class CGService : ICGService, IDisposable
	{
		private readonly ISceneService _sceneService;

		private readonly ILAudioBankManager _audioBankManager;

		private readonly ILSceneAudioManager _sceneAudioManager;

		private readonly CameraService _cameraService;

		private readonly CGControllerFactory _controllerFactory;

		private readonly CGSettingsProvider _settingsService;

		private SceneType _currentSceneType;

		private string _currentCGId;

		private ICGSettings _currentcgSettings;

		private ICGController _currentCGController;

		private CGTransitionParams _currentTransitionParams;

		private CancellationTokenSource _playCts;

		public bool IsPlaying { get; private set; }

		public bool IsStopping { get; private set; }

		public bool IsPausing { get; private set; }

		public CGMode CurrentCGMode { get; private set; }

		public event Action<CGMode, string> OnStart;

		public event Action<CGMode, string> OnLoading;

		public event Action<CGMode, string> OnPlay;

		public event Action<CGMode, string> OnUnloading;

		public event Action<CGMode, string> OnFinish;

		public event Action<CGMode, string> OnStop;

		public event Action<string> OnPause;

		public event Action<string> OnResume;

		public CGService(ISceneService sceneService, ILAudioBankManager audioBankManager, ILSceneAudioManager sceneAudioManager, CameraService cameraService, CGControllerFactory cgControllerFactory, CGSettingsProvider cgSettingsService)
		{
			_sceneService = sceneService;
			_audioBankManager = audioBankManager;
			_sceneAudioManager = sceneAudioManager;
			_cameraService = cameraService;
			_controllerFactory = cgControllerFactory;
			_settingsService = cgSettingsService;
		}

		public void Dispose()
		{
			CancelPlayCG();
			_currentCGController?.Dispose();
		}

		public void PlayCG(SceneType playingSceneType, CGMode cgMode, string cgId, CGTransitionParams transitionParams = default(CGTransitionParams))
		{
			PlayCGInternal(playingSceneType, cgMode, cgId, transitionParams).Forget();
		}

		private async UniTask PlayCGInternal(SceneType playingSceneType, CGMode cgMode, string cgId, CGTransitionParams transitionParams = default(CGTransitionParams))
		{
			if (IsPlaying)
			{
				throw new InvalidOperationException($"[CGService.PlayCG] 目前正在播放 CG：{CurrentCGMode} - {_currentCGId}，請先停止再播放新的。");
			}
			IsPlaying = true;
			CurrentCGMode = cgMode;
			_currentSceneType = playingSceneType;
			_currentCGId = cgId;
			_currentTransitionParams = transitionParams;
			OnStart?.Invoke(CurrentCGMode, cgId);
			_playCts = new CancellationTokenSource();
			if (!transitionParams.DontPlayLeaveTransition_OnStart)
			{
				await _sceneService.PlayTransitionAsync_LeaveScene(_playCts.Token);
			}
			_sceneAudioManager.PauseSceneAudio(playingSceneType);
			_cameraService.ActivateSceneCamera(SceneType.Gameplay, active: false);
			_currentcgSettings = _settingsService.GetSettings(cgId);
			await _audioBankManager.LoadBankAsync(_currentcgSettings.GetAudioBanks());
			_currentCGController = _controllerFactory.Create(_currentcgSettings.GetCGControllerPath());
			OnLoading?.Invoke(cgMode, cgId);
			if (!transitionParams.DontPlayEnterTransition_OnStart)
			{
				await _sceneService.PlayTransitionAsync_EnterScene(_playCts.Token);
			}
			OnPlay?.Invoke(cgMode, cgId);
			await _currentCGController.PlayAsync(cgMode, _playCts.Token);
			_playCts.Dispose();
			_playCts = null;
			await LeaveCGAsync();
			IsPlaying = false;
			OnFinish?.Invoke(cgMode, cgId);
		}

		private async UniTask LeaveCGAsync()
		{
			if (!_currentTransitionParams.DontPlayLeaveTransition_OnFinish)
			{
				await _sceneService.PlayTransitionAsync_LeaveScene();
			}
			_sceneAudioManager.ResumeSceneAudio(_currentSceneType);
			_cameraService.ActivateSceneCamera(SceneType.Gameplay, active: true);
			_audioBankManager.UnloadBank(_currentcgSettings.GetAudioBanks());
			_currentCGController.Dispose();
			_currentCGController = null;
			OnUnloading?.Invoke(CurrentCGMode, _currentCGId);
			if (!_currentTransitionParams.DontPlayEnterTransition_OnFinish)
			{
				await _sceneService.PlayTransitionAsync_EnterScene();
			}
			_currentCGId = null;
			_currentcgSettings = null;
			_currentTransitionParams = default;
		}

		private void CancelPlayCG()
		{
			if (_playCts != null)
			{
				_playCts.Cancel();
				_playCts.Dispose();
				_playCts = null;
			}
		}

		public void StopCG()
		{
			StopCGInternal().Forget();
		}

		private async UniTaskVoid StopCGInternal()
		{
			if (IsPlaying && !IsStopping && _playCts != null)
			{
				IsStopping = true;
				CancelPlayCG();
				_currentCGController.Stop(CurrentCGMode);
				await LeaveCGAsync();
				IsPlaying = false;
				IsStopping = false;
				OnStop?.Invoke(CurrentCGMode, _currentCGId);
			}
		}

		public void PauseCG()
		{
			if (IsPlaying && !IsPausing)
			{
				IsPausing = true;
				_currentCGController.Pause(CurrentCGMode);
				OnPause?.Invoke(_currentCGId);
			}
		}

		public void ResumeCG()
		{
			if (IsPlaying && IsPausing)
			{
				IsPausing = false;
				_currentCGController.Resume(CurrentCGMode);
				OnResume?.Invoke(_currentCGId);
			}
		}

		public void SetCurrentTransitionParams(CGTransitionParams transitionParams)
		{
			_currentTransitionParams = transitionParams;
		}
	}
}
