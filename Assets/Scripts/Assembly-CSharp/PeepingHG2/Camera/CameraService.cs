using System;
using LuXuan.SceneManagement;

namespace PeepingHG2.Camera
{
	public class CameraService
	{
		private readonly CameraControlRepository _cameraControlRepository;

		private readonly CinemachineCameraControlRepository _cinemachineCameraControlRepository;

		public event Action<SceneType, bool> OnSceneCameraActivated;

		public CameraService(CameraControlRepository cameraControlRepository, CinemachineCameraControlRepository cinemachineCameraControlRepository)
		{
			_cameraControlRepository = cameraControlRepository;
			_cinemachineCameraControlRepository = cinemachineCameraControlRepository;
		}

		public void ActivateSceneCamera(SceneType sceneType, bool active)
		{
			foreach (ICameraControl item in _cameraControlRepository.Get(sceneType))
			{
				item.Activate(active);
			}
		}
	}
}
