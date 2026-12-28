using UnityEngine;

namespace LuXuan.Character
{
	public interface IPathfinder
	{
		void SearchPath(Vector3 targetPosition);
	}
}
