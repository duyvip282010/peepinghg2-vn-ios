using System.Collections.Generic;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.Camera
{
	public class CinemachineCameraControlProvider_Mono : ICinemachineCameraControlProvider
	{
		private readonly List<ICinemachineCameraControl> _camControls = new List<ICinemachineCameraControl>();

		private SceneType _sceneType;

		public SceneType SceneType => _sceneType;

		public CinemachineCameraControlProvider_Mono(ISceneService sceneService, SceneType sceneType)
		{
			_sceneType = sceneType;
			CinemachineCameraControl_Mono[] array = Object.FindObjectsByType<CinemachineCameraControl_Mono>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			foreach (CinemachineCameraControl_Mono cinemachineCameraControl_Mono in array)
			{
				if (sceneType == sceneService.GetSceneType(cinemachineCameraControl_Mono.gameObject.scene.name))
				{
					_camControls.Add(cinemachineCameraControl_Mono);
				}
			}
		}

		public IEnumerable<ICinemachineCameraControl> GetAll()
		{
			return _camControls;
		}
	}
}
