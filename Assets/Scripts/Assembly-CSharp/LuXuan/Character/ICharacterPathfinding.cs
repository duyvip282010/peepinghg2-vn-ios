using System;
using UnityEngine;

namespace LuXuan.Character
{
	public interface ICharacterPathfinding : IDisposable
	{
		void SearchPath(Vector3 destination);

		void StopSearchPath();
	}
}
