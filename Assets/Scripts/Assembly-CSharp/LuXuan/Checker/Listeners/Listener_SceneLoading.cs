using System;
using UnityEngine;

namespace LuXuan.Checker.Listeners
{
	[Serializable]
	[AddTypeMenu("Scene/SceneLoading", 0)]
	public class Listener_SceneLoading : Listener
	{
		public enum TimingType
		{
			BeforeSceneLoaded = 0,
			BeforeTransitionShow = 1,
			OnSceneLoaded = 2,
			OnLoadingScreenLoaded = 3,
			BeforeLoadingProgreesStarted = 4,
			LoadingProgressCompleted = 5,
			AfterSceneLoaded = 6,
			AfterTransitionHide = 7
		}

		[Tooltip("要聽取哪個時機觸發的事件。")]
		[SerializeField]
		private TimingType _timing = TimingType.OnSceneLoaded;

		public override void RegisterEvents(Action callback)
		{
			base.RegisterEvents(callback);
		}

		public override void UnregisterEvents(Action callback)
		{
			base.UnregisterEvents(callback);
		}

		private void SceneLoading()
		{
			InvokeEvent();
		}
	}
}
