using System.Threading;
using Cysharp.Threading.Tasks;

namespace LuXuan.SceneManagement
{
	public interface ISceneTransition
	{
		bool IsAllTransitioning { get; }

		UniTask WaitForAllTransition();

		UniTask LeaveSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken));

		UniTask EnterSceneAsync(SceneTransitionContext context, CancellationToken cancellationToken = default(CancellationToken));
	}
}
