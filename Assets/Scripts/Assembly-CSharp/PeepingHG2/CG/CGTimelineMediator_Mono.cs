using System;
using LuXuan.SceneManagement;
using UnityEngine;

namespace PeepingHG2.CG
{
	public class CGTimelineMediator_Mono : MonoBehaviour, ICGTimelineMediator
	{
		private ICGService _cgService;

		public bool IsPlaying => _cgService.IsPlaying;

		public bool IsPausing => _cgService.IsPausing;

		public CGMode CurrentCGMode => _cgService.CurrentCGMode;

		public event Action<CGMode, string> OnStart
		{
			add
			{
				_cgService.OnStart += value;
			}
			remove
			{
				_cgService.OnStart -= value;
			}
		}

		public event Action<CGMode, string> OnLoading
		{
			add
			{
				_cgService.OnLoading += value;
			}
			remove
			{
				_cgService.OnLoading -= value;
			}
		}

		public event Action<CGMode, string> OnPlay
		{
			add
			{
				_cgService.OnPlay += value;
			}
			remove
			{
				_cgService.OnPlay -= value;
			}
		}

		public event Action<CGMode, string> OnUnloading
		{
			add
			{
				_cgService.OnUnloading += value;
			}
			remove
			{
				_cgService.OnUnloading -= value;
			}
		}

		public event Action<CGMode, string> OnFinish
		{
			add
			{
				_cgService.OnFinish += value;
			}
			remove
			{
				_cgService.OnFinish -= value;
			}
		}

		public event Action<CGMode, string> OnStop
		{
			add
			{
				_cgService.OnStop += value;
			}
			remove
			{
				_cgService.OnStop -= value;
			}
		}

		public event Action<string> OnPause
		{
			add
			{
				_cgService.OnPause += value;
			}
			remove
			{
				_cgService.OnPause -= value;
			}
		}

		public event Action<string> OnResume
		{
			add
			{
				_cgService.OnResume += value;
			}
			remove
			{
				_cgService.OnResume -= value;
			}
		}

		public void SetCGService(ICGService cgService)
		{
			_cgService = cgService;
		}

		public void PlayCG(SceneType playingSceneType, CGMode cgMode, string cgId, CGTransitionParams transitionParams = default(CGTransitionParams))
		{
			_cgService.PlayCG(playingSceneType, cgMode, cgId, transitionParams);
		}

		public void StopCG()
		{
			_cgService.StopCG();
		}

		public void PauseCG()
		{
			_cgService.PauseCG();
		}

		public void ResumeCG()
		{
			_cgService.ResumeCG();
		}

		public void SetCurrentTransitionParams(CGTransitionParams transitionParams)
		{
			_cgService.SetCurrentTransitionParams(transitionParams);
		}
	}
}
