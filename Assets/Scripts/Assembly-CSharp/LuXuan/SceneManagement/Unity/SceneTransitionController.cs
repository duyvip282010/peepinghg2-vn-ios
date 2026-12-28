using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LuXuan.SceneManagement.Unity
{
	public abstract class SceneTransitionController : MonoBehaviour, ISceneTransition
	{
		public abstract bool IsAllTransitioning { get; }

		public abstract UniTask WaitForAllTransition();

		public abstract UniTask LeaveSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken));

		public abstract UniTask EnterSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken));

		protected virtual void Awake()
		{
			Object.DontDestroyOnLoad(gameObject);
		}
	}
}
