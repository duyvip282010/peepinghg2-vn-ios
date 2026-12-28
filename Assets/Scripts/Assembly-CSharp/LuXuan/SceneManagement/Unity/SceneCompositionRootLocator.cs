using System;
using UnityEngine;
using VContainer.Unity;

namespace LuXuan.SceneManagement.Unity
{
	public class SceneCompositionRootLocator : ISceneCompositionRootLocator
	{
		public TRoot GetCompositionRoot<TRoot>() where TRoot : LifetimeScope
		{
			if (UnityEngine.Object.FindAnyObjectByType<TRoot>() != null)
			{
				return UnityEngine.Object.FindFirstObjectByType<TRoot>();
			}
			throw new NullReferenceException("找不到場景的組合根「" + typeof(TRoot).Name + "」，請確認是否已經加入到場景中。");
		}
	}
}
