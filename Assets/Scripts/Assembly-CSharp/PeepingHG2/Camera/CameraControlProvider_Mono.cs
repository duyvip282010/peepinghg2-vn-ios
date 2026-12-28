using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.Camera
{
	public class CameraControlProvider_Mono : ICameraControlProvider
	{
		private readonly List<ICameraControl> _camControls = new List<ICameraControl>();

		private SceneType _sceneType;

		public SceneType SceneType => _sceneType;

		public CameraControlProvider_Mono(ISceneService sceneService, SceneType sceneType)
		{
			_sceneType = sceneType;
			CameraControl_Mono[] array = Object.FindObjectsByType<CameraControl_Mono>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (CameraControl_Mono cameraControl_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(cameraControl_Mono.gameObject.scene.name))
				{
					_camControls.Add(cameraControl_Mono);
				}
			}
		}

		public IEnumerable<ICameraControl> GetAll()
		{
			return _camControls;
		}
	}
}
