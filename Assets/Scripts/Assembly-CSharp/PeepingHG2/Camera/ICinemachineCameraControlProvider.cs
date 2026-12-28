using System.Collections.Generic;
using LuXuan.SceneManagement;

namespace PeepingHG2.Camera
{
	public interface ICinemachineCameraControlProvider
	{
		SceneType SceneType { get; }

		IEnumerable<ICinemachineCameraControl> GetAll();
	}
}
