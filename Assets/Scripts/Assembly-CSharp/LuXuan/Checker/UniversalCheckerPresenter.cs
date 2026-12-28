using UnityEngine;
using VContainer;

namespace LuXuan.Checker
{
	public class UniversalCheckerPresenter
	{
		public UniversalCheckerPresenter(IObjectResolver container)
		{
			UniversalChecker_Mono[] array = Object.FindObjectsByType<UniversalChecker_Mono>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].InjectGroup(container);
			}
		}
	}
}
