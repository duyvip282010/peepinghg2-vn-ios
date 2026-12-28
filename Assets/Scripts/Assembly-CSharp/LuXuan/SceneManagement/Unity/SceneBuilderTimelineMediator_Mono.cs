using System;
using UnityEngine;

namespace LuXuan.SceneManagement.Unity
{
	public class SceneBuilderTimelineMediator_Mono : MonoBehaviour, ISceneBuilderTimelineMediator
	{
		private ISceneBuilder _sceneBuilder;

		public bool IsLoadAndBuilding => _sceneBuilder.IsLoadAndBuilding;

		public event Action<string> BeforeLoadAndBuild
		{
			add
			{
				_sceneBuilder.BeforeLoadAndBuild += value;
			}
			remove
			{
				_sceneBuilder.BeforeLoadAndBuild -= value;
			}
		}

		public event Action<string> OnLoadAndBuild
		{
			add
			{
				_sceneBuilder.OnLoadAndBuild += value;
			}
			remove
			{
				_sceneBuilder.OnLoadAndBuild -= value;
			}
		}

		public event Action<string> AfterLoadAndBuild
		{
			add
			{
				_sceneBuilder.AfterLoadAndBuild += value;
			}
			remove
			{
				_sceneBuilder.AfterLoadAndBuild -= value;
			}
		}

		public void SetSceneBuilder(ISceneBuilder sceneBuilder)
		{
			_sceneBuilder = sceneBuilder;
		}

		public void LoadAndBuildAsync(string sceneName, bool playLeaveTransition = true, bool playEnterTransition = true, Action<string> beforeCallback = null, Action<string> onCallback = null, Action<string> afterCallback = null)
		{
			_sceneBuilder.LoadAndBuildAsync(sceneName, playLeaveTransition, playEnterTransition, beforeCallback, onCallback, afterCallback);
		}
	}
}
