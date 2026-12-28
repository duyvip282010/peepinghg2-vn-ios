using System.Collections.Generic;
using LuXuan.SceneManagement;

namespace PeepingHG2.Camera
{
	public interface ICameraControlProvider
	{
		SceneType SceneType { get; }

		IEnumerable<ICameraControl> GetAll();
	}
}
