using System;
using Cysharp.Threading.Tasks;
using LuXuan.SceneManagement;

namespace LuXuan.Teleport
{
	public class TeleportService : ITeleportService
	{
		private readonly ISceneService _sceneService;

		private readonly ISceneBuilder _sceneBuilder;

		private ITeleportPoint[] _teleportPoints;

		public bool IsTeleporting { get; private set; }

		public string CurrentGameplayScene => _sceneService.GetLoadedScene(SceneType.Gameplay);

		public event Action BeforeTeleporting;

		public event Action<TeleportDetails> OnTeleporting;

		public event Action AfterTeleporting;

		public TeleportService(ISceneService sceneService, ISceneBuilder sceneBuilder)
		{
			_sceneService = sceneService;
			_sceneBuilder = sceneBuilder;
		}

		public void SetTeleportPoints(ITeleportPoint[] teleportPoints)
		{
			_teleportPoints = teleportPoints;
		}

		public UniTask Teleport(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true)
		{
			if (sceneName == CurrentGameplayScene)
			{
				return TeleportToSameScene(teleportPointId, playLeaveTransition, playEnterTransition);
			}
			return TeleportToOtherScene(sceneName, teleportPointId, playLeaveTransition, playEnterTransition);
		}

		public async UniTask TeleportToSameScene(string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true)
		{
			BeforeTeleporting?.Invoke();
			IsTeleporting = true;
			if (playLeaveTransition)
			{
				await _sceneService.PlayTransitionAsync_LeaveScene();
			}
			ITeleportPoint teleportPoint = FindTeleportPoint(teleportPointId);
			OnTeleporting?.Invoke(teleportPoint.Details);
			if (playEnterTransition)
			{
				await _sceneService.PlayTransitionAsync_EnterScene();
			}
			IsTeleporting = false;
			AfterTeleporting?.Invoke();
		}

		public async UniTask TeleportToOtherScene(string sceneName, string teleportPointId, bool playLeaveTransition = true, bool playEnterTransition = true)
		{
			BeforeTeleporting?.Invoke();
			IsTeleporting = true;
			await _sceneBuilder.LoadAndBuildAsync(sceneName, playLeaveTransition, playEnterTransition, null, OnLoadAndBuild);
			IsTeleporting = false;
			AfterTeleporting?.Invoke();
			void OnLoadAndBuild(string text)
			{
				ITeleportPoint teleportPoint = FindTeleportPoint(teleportPointId);
				OnTeleporting?.Invoke(teleportPoint.Details);
			}
		}

		private ITeleportPoint FindTeleportPoint(string teleportPointId)
		{
			ITeleportPoint teleportPoint = null;
			ITeleportPoint[] teleportPoints = _teleportPoints;
			foreach (ITeleportPoint teleportPoint2 in teleportPoints)
			{
				if (teleportPoint2.Id == teleportPointId)
				{
					teleportPoint = teleportPoint2;
					break;
				}
			}
			if (teleportPoint == null)
			{
				throw new Exception("[TeleportService.TeleportToSameScene] 找不到 ID 為 " + teleportPointId + " 的傳送點。");
			}
			return teleportPoint;
		}
	}
}
