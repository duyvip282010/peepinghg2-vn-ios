using System;
using LuXuan.SceneManagement;

namespace PeepingHG2.CG
{
	public interface ICGService : IDisposable
	{
		bool IsPlaying { get; }

		bool IsPausing { get; }

		CGMode CurrentCGMode { get; }

		event Action<CGMode, string> OnStart;

		event Action<CGMode, string> OnLoading;

		event Action<CGMode, string> OnPlay;

		event Action<CGMode, string> OnUnloading;

		event Action<CGMode, string> OnFinish;

		event Action<CGMode, string> OnStop;

		event Action<string> OnPause;

		event Action<string> OnResume;

		void PlayCG(SceneType playingSceneType, CGMode cgMode, string cgId, CGTransitionParams transitionParams = default(CGTransitionParams));

		void StopCG();

		void PauseCG();

		void ResumeCG();

		void SetCurrentTransitionParams(CGTransitionParams transitionParams);
	}
}
