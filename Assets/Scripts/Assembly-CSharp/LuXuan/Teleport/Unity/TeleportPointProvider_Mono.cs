using UnityEngine;

namespace LuXuan.Teleport.Unity
{
	public class TeleportPointProvider_Mono : ITeleportPointProvider
	{
		private readonly TeleportPoint_Mono[] _teleportPoints;

		public TeleportPointProvider_Mono()
		{
			_teleportPoints = Object.FindObjectsByType<TeleportPoint_Mono>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		}

		public ITeleportPoint[] GetAll()
		{
			return _teleportPoints;
		}
	}
}
